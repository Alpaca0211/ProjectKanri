using System.ComponentModel.DataAnnotations; 
using Microsoft.AspNetCore.Authentication; 
using Microsoft.AspNetCore.Identity; 
using Microsoft.AspNetCore.Mvc; 
using Microsoft.AspNetCore.Mvc.RazorPages; 
using WebApplication1.Models; 

namespace WebApplication1.Areas.Identity.Pages.Account; 

public class LoginModel : PageModel 
{ 
    private readonly SignInManager<ApplicationUser> _signInManager; 
    private readonly UserManager<ApplicationUser> _userManager; 
    private readonly ILogger<LoginModel> _logger; 

    public LoginModel(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, ILogger<LoginModel> logger) 
    { 
        _signInManager = signInManager; 
        _userManager = userManager; 
        _logger = logger; 
    } 

    [BindProperty] 
    public InputModel Input { get; set; } = new(); 

    public string? ReturnUrl { get; set; } 

    public class InputModel 
    { 
        [Required] 
        [EmailAddress] 
        public string Email { get; set; } = string.Empty; 

        [Required] 
        [DataType(DataType.Password)] 
        public string Password { get; set; } = string.Empty; 

        [Display(Name = "Remember me?")] 
        public bool RememberMe { get; set; } 
    } 

    public async Task OnGetAsync(string? returnUrl = null) 
    { 
        ReturnUrl = returnUrl ?? Url.Content("~/"); 
        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme); 
    } 

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null) 
    { 
        returnUrl ??= Url.Content("~/"); 
        if (ModelState.IsValid) 
        { 
            var user = await _userManager.FindByEmailAsync(Input.Email); 
            if (user == null) 
            { 
                ModelState.AddModelError(string.Empty, "Invalid login attempt."); 
                return Page(); 
            } 
            var result = await _signInManager.PasswordSignInAsync(user.UserName!, Input.Password, Input.RememberMe, lockoutOnFailure: true); 
            if (result.Succeeded) 
            { 
                _logger.LogInformation("User logged in."); 
                return LocalRedirect(returnUrl); 
            } 
            if (result.IsLockedOut) 
            { 
                ModelState.AddModelError(string.Empty, "Account locked out."); 
                return Page(); 
            } 
            if (result.RequiresTwoFactor) 
            { 
                return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe }); 
            } 
            if (result.IsNotAllowed) 
            { 
                ModelState.AddModelError(string.Empty, "Email not confirmed."); 
                return Page(); 
            } 
            ModelState.AddModelError(string.Empty, "Invalid login attempt."); 
        } 
        return Page(); 
    } 
}
