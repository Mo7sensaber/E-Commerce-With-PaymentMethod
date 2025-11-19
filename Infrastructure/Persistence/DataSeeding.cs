using Domain.Model.IdentityModule;
using Domain.Model.OederModule;
using Domain.Model.Products;
using Domain.RepoInterface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Identity;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistence
{
    public class DataSeeding(StoreDBContext context,UserManager<ApplicationUser> user,RoleManager<IdentityRole> role,
        IdentityContext identityContext) : IDataSeed
    {
        public async Task DataSeedAsync()
        {
            if ((await context.Database.GetPendingMigrationsAsync()).Any())
            {
                await context.Database.MigrateAsync();
            }
            if (!context.brands.Any())
            {
                var brands = File.OpenRead(@"..\Infrastructure\Persistence\Data\DataSeeds\brands.json");
                var product =await JsonSerializer.DeserializeAsync<List<ProductBrand>>(brands);
                if (product != null && product.Any())
                {
                    await context.brands.AddRangeAsync(product);

                    await context.SaveChangesAsync();

                }
            }
            if (!context.types.Any())
            {
                var TypesData= File.OpenRead(@"..\Infrastructure\Persistence\Data\DataSeeds\types.json");
                var Typs =await JsonSerializer.DeserializeAsync<List<ProductType>>(TypesData);
                if(Typs !=null && Typs.Any())
                {
                    await context.types.AddRangeAsync(Typs);

                    await context.SaveChangesAsync();

                }
            }
            if (!context.products.Any())
            {
                var ProductsData = File.OpenRead(@"..\Infrastructure\Persistence\Data\DataSeeds\products.json");
                var products = await JsonSerializer.DeserializeAsync<List<Product>>(ProductsData);
                if (products != null && products.Any())
                {
                    await context.products.AddRangeAsync(products);
                    await context.SaveChangesAsync();

                }
            }
            if (!context.Set<DelevaryMethod>().Any())
            {
                var DelevaryData = File.OpenRead(@"..\Infrastructure\Persistence\Data\DataSeeds\delivery.json");
                var DelevaryMethods = await JsonSerializer.DeserializeAsync<List<DelevaryMethod>>(DelevaryData);
                if (DelevaryMethods != null && DelevaryMethods.Any())
                {
                    await context.Set<DelevaryMethod>().AddRangeAsync(DelevaryMethods);
                    await context.SaveChangesAsync();
                }
            }
        }

        public async Task IdentityDataSeedAsync()
        {


            try
            {
                if (!role.Roles.Any())
                {
                    await role.CreateAsync(new IdentityRole("Admin"));
                    await role.CreateAsync(new IdentityRole("SuperAdmin"));

                }
                if (!user.Users.Any())
                {
                    var User1 = new ApplicationUser
                    {
                        PhoneNumber = "01032999016",
                        DisplayName = "Mohsen Saber",
                        UserName = "MohsenSaber",
                        Email = "MohsenSaber682003@gmail.com",
                    };
                    var User2 = new ApplicationUser
                    {
                        DisplayName = "Ziad Sobhy",
                        UserName = "ZiadSobhy",
                        Email = "ZiadSobhy@gmail.com",
                        PhoneNumber = "01023226538",
                    };
                    await user.CreateAsync(User1, "Mohsen1234#");
                    await user.CreateAsync(User2, "Ziad1234#");
                    await user.AddToRoleAsync(User1, "SuperAdmin");
                    await user.AddToRoleAsync(User2, "Admin");
                }
                await identityContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
            }
        }
    }
}
