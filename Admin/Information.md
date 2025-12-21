## Add Migration
Add-Migration Initial -OutputDir Data\Migrations

## Update Database
Update-Database

## Remove Last Migration
Remove-Migration -Project Admin -StartupProject Admin



//Create Role
//using (var scope = app.Services.CreateScope())
//{
//    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

//    string[] roles = { "Admin", "Manager" };

//    foreach (var role in roles)
//    {
//        if (!await roleManager.RoleExistsAsync(role))
//        {
//            await roleManager.CreateAsync(new IdentityRole(role));
//        }
//    }
//}

//Assign Role
//using (var scope = app.Services.CreateScope())
//{
//    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

//    var adminEmail = "super@admin.io";
//    var user = await userManager.FindByEmailAsync(adminEmail);

//    if (user != null && !await userManager.IsInRoleAsync(user, "Admin"))
//    {
//        await userManager.AddToRoleAsync(user, "Admin");
//    }
//}