using FastKart101.Migrations.Abstraction;
using FastKart101.Models;
using FastKart101.UserViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FastKart101.Controllers;


    public class AccountController(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager, IEmailService _emailService) : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }




    public async Task<IActionResult> Test()
    {
        await _emailService.SendEmailAsync("tagizadesaleh09@gmail.com", "MPA-101", "<h1 style='color:red' >Email service is done <h1> ");

        return Ok("Ok");
    }





    [HttpPost]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existUser = await _userManager.FindByNameAsync(vm.UserName);
            if (existUser != null)
            {
                ModelState.AddModelError("UserName", "Artiq Movcuddur");
            }
            existUser = await _userManager.FindByEmailAsync(vm.EmailAddress);
            if (existUser != null)
            {
                ModelState.AddModelError("EmailAddress", "Artiq Movcuddur");
            }
            AppUser appUser = new()
            {
                UserName = vm.UserName,
                FullName = vm.FullName,
                Email = vm.EmailAddress
            };

        var result = await _userManager.CreateAsync(appUser, vm.Password);
            if (!result.Succeeded)
            {

            }
        await SendConfigurationMailAsync(appUser);
      
        return RedirectToAction("Index", "Home");
     
    }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
    [HttpPost]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }
        var emailResult = await _userManager.FindByEmailAsync(vm.EmailAddress);
        if (emailResult is null)
        {
            ModelState.AddModelError("", "Yalnis Daxil etdiniz");
            return View(vm);
        }
        if (!emailResult.EmailConfirmed)
        {
            ModelState.AddModelError("", "emaili confirm edin");
            return View(vm);
        }

        var loginResult = await _userManager.CheckPasswordAsync(emailResult, vm.Password);
        if (!loginResult)
        {
            ModelState.AddModelError("", "Yalnis daxil etdiniz");
        
            return View(vm);
        }
        await _signInManager.SignInAsync(emailResult, false);
        return RedirectToAction("Index", "Home");
    }
        public async Task<IActionResult> LogOut()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
    private async Task SendConfigurationMailAsync(AppUser user)
    {

        string token = await _userManager.GenerateEmailConfirmationTokenAsync(user);


        var url = Url.Action("ConfirmEmail", "Auth", new { token = token, userId = user.Id }, Request.Scheme);

        await _emailService.SendEmailAsync(user.Email!, "Conform your email", url!);


    }
    public async Task<IActionResult> ConfirmEmail(string token, string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return NotFound();
        }
        var result = await _userManager.ConfirmEmailAsync(user, token);

        if (!result.Succeeded)
        {
            return BadRequest();
        }

        await _signInManager.SignInAsync(user, false);

        return RedirectToAction("Index", "Home");
       
    }
}
    

