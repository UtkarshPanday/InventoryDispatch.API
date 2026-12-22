using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Products;
using InventoryDispatch.API.Models.Master;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Products
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // GET ALL ACTIVE PRODUCTS
        // =====================================================

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .Where(x => x.Status)
                .OrderBy(x => x.ProductName)
                .ToListAsync();
        }

        // =====================================================
        // GET PRODUCT BY ID
        // =====================================================

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.Status);
        }

        // =====================================================
        // GENERATE NEXT PRODUCT CODE
        // =====================================================

        public async Task<string> GenerateNextProductCodeAsync()
        {
            // Inspect ALL existing Product records (including inactive / soft-deleted rows)
            var allCodes = await _context.Products
                .Select(x => x.ProductCode)
                .ToListAsync();

            int maxNumber = 0;
            var regExp = new Regex(@"PRD[-_]?(\d+)", RegexOptions.IgnoreCase);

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
                string candidate = $"PRD-{candidateNumber:D6}";
                if (!existingSet.Contains(candidate.ToLower()))
                {
                    return candidate;
                }
                candidateNumber++;
            }
        }

        // =====================================================
        // CREATE PRODUCT
        // =====================================================

        public async Task<Product> CreateAsync(Product product)
        {
            // Product Name Required
            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                throw new InvalidOperationException(
                    "Product name is required.");
            }

            // Category Validation
            var categoryExists =
                await _context.Categories.AnyAsync(x =>
                    x.Id == product.CategoryId &&
                    x.Status);

            if (!categoryExists)
            {
                throw new InvalidOperationException(
                    "Selected category does not exist or is inactive.");
            }

            string codeToUse = product.ProductCode?.Trim() ?? string.Empty;

            // Check if code is missing OR already exists in DB (across ALL products, active or inactive)
            bool codeAlreadyExists = !string.IsNullOrEmpty(codeToUse) &&
                await _context.Products.AnyAsync(x => x.ProductCode.ToLower() == codeToUse.ToLower());

            if (string.IsNullOrWhiteSpace(codeToUse) || codeAlreadyExists)
            {
                codeToUse = await GenerateNextProductCodeAsync();
            }

            product.ProductCode = codeToUse;
            product.ProductName = product.ProductName.Trim();

            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;

            _context.Products.Add(product);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException pgEx && pgEx.SqlState == "23505")
            {
                // Handle concurrency unique index collision safely
                _context.Entry(product).State = EntityState.Detached;

                codeToUse = await GenerateNextProductCodeAsync();
                product.ProductCode = codeToUse;
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
            }

            return product;
        }

        // =====================================================
        // UPDATE PRODUCT
        // =====================================================

        public async Task<Product?> UpdateAsync(Product product)
        {
            var existing =
                await _context.Products.FindAsync(product.Id);

            if (existing == null)
                return null;

            // Product Code Required
            if (string.IsNullOrWhiteSpace(product.ProductCode))
            {
                throw new InvalidOperationException(
                    "Product code is required.");
            }

            // Product Name Required
            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                throw new InvalidOperationException(
                    "Product name is required.");
            }

            // Category Validation
            var categoryExists =
                await _context.Categories.AnyAsync(x =>
                    x.Id == product.CategoryId &&
                    x.Status);

            if (!categoryExists)
            {
                throw new InvalidOperationException(
                    "Selected category does not exist or is inactive.");
            }

            // Duplicate Product Code Validation across ALL products
            var duplicateCode =
                await _context.Products.AnyAsync(x =>
                    x.Id != product.Id &&
                    x.ProductCode.ToLower() == product.ProductCode.Trim().ToLower());

            if (duplicateCode)
            {
                throw new InvalidOperationException(
                    "Product code already exists.");
            }

            existing.CategoryId = product.CategoryId;
            existing.ProductCode = product.ProductCode.Trim();
            existing.ProductName = product.ProductName.Trim();
            existing.Description = product.Description;
            existing.Status = product.Status;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existing;
        }

        // =====================================================
        // SOFT DELETE PRODUCT
        // =====================================================

        public async Task<bool> DeleteAsync(int id)
        {
            var product =
                await _context.Products.FindAsync(id);

            if (product == null)
                return false;

            if (!product.Status)
                return false;

            product.Status = false;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
