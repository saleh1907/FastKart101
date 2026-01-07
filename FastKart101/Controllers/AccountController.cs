using FastKart101.Models;
using FastKart101.UserViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FastKart101.Controllers;


    public class AccountController(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager) : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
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
        }
    

