using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Inventory;
using InventoryDispatch.API.Models.Inventory;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Inventory
{
    public class ProductSkuRepository : IProductSkuRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductSkuRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // GET ALL ACTIVE SKUs
        // =====================================================

        public async Task<List<ProductSku>> GetAllAsync()
        {
            return await _context.ProductSkus
                .Include(x => x.Product)
                .Where(x => x.Status)
                .OrderBy(x => x.SkuCode)
                .ToListAsync();
        }

        // =====================================================
        // GET SKU BY ID
        // =====================================================

        public async Task<ProductSku?> GetByIdAsync(int id)
        {
            return await _context.ProductSkus
                .Include(x => x.Product)
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.Status);
        }

        // =====================================================
        // GENERATE NEXT SKU CODE
        // =====================================================

        public async Task<string> GenerateNextSkuCodeAsync()
        {
            // Inspect ALL existing ProductSku records (including soft-deleted / inactive rows)
            var allCodes = await _context.ProductSkus
                .Select(x => x.SkuCode)
                .ToListAsync();

            int maxNumber = 0;
            var regExp = new Regex(@"SKU[-_]?(\d+)", RegexOptions.IgnoreCase);

            foreach (var code in allCodes)
            {
                if (string.IsNullOrWhiteSpace(code)) continue;

                var match = regExp.Match(code.Trim());
                if (match.Success && match.Groups.Count > 1)
                {
                    if (int.TryParse(match.Groups[1].Value, out int number))
                    {
                        if (number > maxNumber)
                        {
                            maxNumber = number;
                        }
                    }
                }
            }

            int candidateNumber = maxNumber + 1;
            var existingSet = allCodes
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim().ToLower())
                .ToHashSet();

            while (true)
            {
                string candidate = $"SKU-{candidateNumber:D6}";
                if (!existingSet.Contains(candidate.ToLower()))
                {
                    return candidate;
                }
                candidateNumber++;
            }
        }

        // =====================================================
        // CREATE SKU
        // =====================================================

        public async Task<ProductSku> CreateAsync(
            ProductSku productSku)
        {
            // Packing Size Required
            if (productSku.PackingSize <= 0)
            {
                throw new InvalidOperationException(
                    "Packing size must be greater than zero.");
            }

            // Packing Unit Required
            if (string.IsNullOrWhiteSpace(productSku.PackingUnit))
            {
                throw new InvalidOperationException(
                    "Packing unit is required.");
            }

            // Product Validation
            var productExists =
                await _context.Products.AnyAsync(x =>
                    x.Id == productSku.ProductId &&
                    x.Status);

            if (!productExists)
            {
                throw new InvalidOperationException(
                    "Selected product does not exist or is inactive.");
            }

            // Barcode uniqueness check if provided
            if (!string.IsNullOrWhiteSpace(productSku.Barcode))
            {
                var barcodeTrimmed = productSku.Barcode.Trim().ToLower();
                var duplicateBarcode = await _context.ProductSkus.AnyAsync(x =>
                    x.Barcode != null && x.Barcode.Trim().ToLower() == barcodeTrimmed);

                if (duplicateBarcode)
                {
                    throw new InvalidOperationException(
                        "Barcode already exists on another SKU.");
                }

                productSku.Barcode = productSku.Barcode.Trim();
            }

            string codeToUse = productSku.SkuCode?.Trim() ?? string.Empty;

            // Check if code is missing OR already exists in DB (across ALL active/inactive SKUs)
            bool codeAlreadyExists = !string.IsNullOrEmpty(codeToUse) &&
                await _context.ProductSkus.AnyAsync(x => x.SkuCode.ToLower() == codeToUse.ToLower());

            if (string.IsNullOrWhiteSpace(codeToUse) || codeAlreadyExists)
            {
                codeToUse = await GenerateNextSkuCodeAsync();
            }

            productSku.SkuCode = codeToUse;
            productSku.PackingUnit = productSku.PackingUnit.Trim();
            productSku.CreatedAt = DateTime.UtcNow;
            productSku.UpdatedAt = DateTime.UtcNow;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                productSku.ReferenceId = "TEMP";
                _context.ProductSkus.Add(productSku);
                await _context.SaveChangesAsync();

                // Generate ReferenceId from the newly created Id
                productSku.ReferenceId = $"SKU-{productSku.Id:D6}";
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return productSku;
            }
            catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException pgEx && pgEx.SqlState == "23505")
            {
                await transaction.RollbackAsync();

                // Retry once with new generated code in case of unique constraint collision
                _context.Entry(productSku).State = EntityState.Detached;
                codeToUse = await GenerateNextSkuCodeAsync();
                productSku.SkuCode = codeToUse;
                productSku.ReferenceId = "TEMP";

                using var retryTransaction = await _context.Database.BeginTransactionAsync();
                _context.ProductSkus.Add(productSku);
                await _context.SaveChangesAsync();

                productSku.ReferenceId = $"SKU-{productSku.Id:D6}";
                await _context.SaveChangesAsync();

                await retryTransaction.CommitAsync();
                return productSku;
            }
        }

        // =====================================================
        // UPDATE SKU
        // =====================================================

        public async Task<ProductSku?> UpdateAsync(
            ProductSku productSku)
        {
            var existing =
                await _context.ProductSkus
                    .FindAsync(productSku.Id);

            if (existing == null)
                return null;

            // SKU Code Required
            if (string.IsNullOrWhiteSpace(productSku.SkuCode))
            {
                throw new InvalidOperationException(
                    "SKU code is required.");
            }

            // Packing Size Required
            if (productSku.PackingSize <= 0)
            {
                throw new InvalidOperationException(
                    "Packing size must be greater than zero.");
            }

            // Packing Unit Required
            if (string.IsNullOrWhiteSpace(productSku.PackingUnit))
            {
                throw new InvalidOperationException(
                    "Packing unit is required.");
            }

            // Product Validation
            var productExists =
                await _context.Products.AnyAsync(x =>
                    x.Id == productSku.ProductId &&
                    x.Status);

            if (!productExists)
            {
                throw new InvalidOperationException(
                    "Selected product does not exist or is inactive.");
            }

            // Duplicate SKU Code Validation across ALL records
            var duplicateSkuCode =
                await _context.ProductSkus.AnyAsync(x =>
                    x.Id != productSku.Id &&
                    x.SkuCode.ToLower() == productSku.SkuCode.Trim().ToLower());

            if (duplicateSkuCode)
            {
                throw new InvalidOperationException(
                    "SKU code already exists.");
            }

            // Barcode uniqueness check if provided
            if (!string.IsNullOrWhiteSpace(productSku.Barcode))
            {
                var barcodeTrimmed = productSku.Barcode.Trim().ToLower();
                var duplicateBarcode = await _context.ProductSkus.AnyAsync(x =>
                    x.Id != productSku.Id &&
                    x.Barcode != null && x.Barcode.Trim().ToLower() == barcodeTrimmed);

                if (duplicateBarcode)
                {
                    throw new InvalidOperationException(
                        "Barcode already exists on another SKU.");
                }

                existing.Barcode = productSku.Barcode.Trim();
            }
            else
            {
                existing.Barcode = null;
            }

            existing.ProductId = productSku.ProductId;
            existing.SkuCode = productSku.SkuCode.Trim();
            existing.PackingSize = productSku.PackingSize;
            existing.PackingUnit = productSku.PackingUnit.Trim();
            existing.Status = productSku.Status;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existing;
        }

        // =====================================================
        // SOFT DELETE SKU
        // =====================================================

        public async Task<bool> DeleteAsync(int id)
        {
            var productSku =
                await _context.ProductSkus
                    .FindAsync(id);

            if (productSku == null)
                return false;

            if (!productSku.Status)
                return false;

            productSku.Status = false;
            productSku.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
