// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#nullable disable

using System.ComponentModel.DataAnnotations;
using AutoDetailingStudio.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using static AutoDetailingStudio.Common.EntityValidation.User;

namespace AutoDetailingStudio.Web.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class IndexModel : PageModel
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;

    public IndexModel(
        UserManager<User> userManager,
        SignInManager<User> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public string Username { get; set; }

    public string Email { get; set; }

    [TempData]
    public string StatusMessage { get; set; }

    [BindProperty]
    public InputModel Input { get; set; }

    public class InputModel
    {
        [Required]
        [StringLength(FirstNameMaxLength,
            MinimumLength = FirstNameMinLength)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(LastNameMaxLength,
            MinimumLength = LastNameMinLength)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [RegularExpression(
            @"^(?:0[0-9]{9}|\+359[0-9]{9})$",
            ErrorMessage = "Please enter a valid Bulgarian phone number.")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }
    }

    private async Task LoadAsync(User user)
    {
        Username = await _userManager.GetUserNameAsync(user);
        Email = await _userManager.GetEmailAsync(user);

        Input = new InputModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = await _userManager.GetPhoneNumberAsync(user)
        };
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return NotFound();
        }

        await LoadAsync(user);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await LoadAsync(user);
            return Page();
        }

        user.FirstName = Input.FirstName;
        user.LastName = Input.LastName;

        var phoneNumber = await _userManager.GetPhoneNumberAsync(user);

        IdentityResult result;

        if (Input.PhoneNumber != phoneNumber)
        {
            result = await _userManager.SetPhoneNumberAsync(
                user, Input.PhoneNumber);
        }
        else
        {
            result = await _userManager.UpdateAsync(user);
        }

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            await LoadAsync(user);

            return Page();
        }

        await _signInManager.RefreshSignInAsync(user);

        StatusMessage = "Your profile has been updated.";

        return RedirectToPage();
    }
}