using Microsoft.Playwright;
using System;
using System.Threading.Tasks;

public class ShineLogin : IAsyncDisposable
{
    private IPlaywright _playwright;
    private IBrowser _browser;
    private IPage _page;
    private ILocator _emailField;
    private ILocator _passwordField;
    private ILocator _loginButton;
    private ILocator _otpButton;
    private ILocator _keepSignedInCheckbox;
    private ILocator _forgotPasswordLink;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false
        });
        _page = await _browser.NewPageAsync();
        
        // Initialize locators
        _emailField = _page.Locator("#id_email_login");
        _passwordField = _page.Locator("#id_password");
        _loginButton = _page.Locator(".cls_base_1_pw_login_btn");
        _otpButton = _page.Locator("#id_base_1_request_otp");
        _keepSignedInCheckbox = _page.Locator("#kmsi");
        _forgotPasswordLink = _page.Locator(".cls_frgt_pwd");
    }

    public async Task NavigateToLoginAsync()
    {
        await _page.GotoAsync("https://www.shine.com/myshine/login/");
        await _page.SetViewportSizeAsync(1920, 1080);
    }

    public async Task LoginWithCredentialsAsync(string email, string password)
    {
        // Wait for email field and enter email
        await _emailField.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await _emailField.ClearAsync();
        await _emailField.FillAsync(email);

        // Enter password
        await _passwordField.ClearAsync();
        await _passwordField.FillAsync(password);

        // Click login button
        await _loginButton.ClickAsync();
    }

    public async Task LoginWithOTPAsync(string email)
    {
        // Enter email for OTP login
        await _emailField.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await _emailField.ClearAsync();
        await _emailField.FillAsync(email);

        // Click on "Login with OTP" button
        await _otpButton.ClickAsync();
    }

    public async Task EnterOTPAsync(string otp1, string otp2, string otp3, string otp4)
    {
        // Wait for OTP fields to be visible and enter OTP
        var otpField1 = _page.Locator(".cls_otp_input_0");
        var otpField2 = _page.Locator(".cls_otp_input_1");
        var otpField3 = _page.Locator(".cls_otp_input_2");
        var otpField4 = _page.Locator(".cls_otp_input_3");
        
        await otpField1.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        
        await otpField1.ClearAsync();
        await otpField1.FillAsync(otp1);
        await otpField2.ClearAsync();
        await otpField2.FillAsync(otp2);
        await otpField3.ClearAsync();
        await otpField3.FillAsync(otp3);
        await otpField4.ClearAsync();
        await otpField4.FillAsync(otp4);

        // Click continue button
        var continueButton = _page.Locator("#id_email_pivot_otp_submit");
        await continueButton.ClickAsync();
    }

    public async Task ToggleKeepMeSignedInAsync(bool keepSignedIn)
    {
        var isChecked = await _keepSignedInCheckbox.IsCheckedAsync();
        
        if (keepSignedIn && !isChecked)
        {
            await _keepSignedInCheckbox.ClickAsync();
        }
        else if (!keepSignedIn && isChecked)
        {
            await _keepSignedInCheckbox.ClickAsync();
        }
    }

    public async Task ClickForgotPasswordAsync()
    {
        await _forgotPasswordLink.ClickAsync();
    }

    public async Task<bool> IsErrorDisplayedAsync()
    {
        try
        {
            var errorElement = _page.Locator(".errormsg");
            await errorElement.WaitForAsync(new LocatorWaitForOptions { 
                State = WaitForSelectorState.Visible, 
                Timeout = 5000 
            });
            return await errorElement.IsVisibleAsync() && !string.IsNullOrEmpty(await errorElement.TextContentAsync());
        }
        catch (TimeoutException)
        {
            return false;
        }
    }

    public async Task<string> GetErrorMessageAsync()
    {
        try
        {
            var errorElement = _page.Locator(".errormsg");
            if (await errorElement.IsVisibleAsync())
            {
                return await errorElement.TextContentAsync() ?? string.Empty;
            }
            return string.Empty;
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    public async Task<bool> IsLoginSuccessfulAsync()
    {
        try
        {
            // Wait for URL change or successful login indicator
            await _page.WaitForURLAsync("**/myshine/**", new PageWaitForURLOptions { Timeout = 10000 });
            return true;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }

    public async Task WaitForPageLoadAsync()
    {
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async ValueTask DisposeAsync()
    {
        if (_browser != null)
        {
            await _browser.CloseAsync();
            _browser = null;
        }
        
        _playwright?.Dispose();
    }

    // Example usage
    public static async Task Main(string[] args)
    {
        await using var shineLogin = new ShineLogin();
        
        try
        {
            await shineLogin.InitializeAsync();
            await shineLogin.NavigateToLoginAsync();
            await shineLogin.WaitForPageLoadAsync();
            
            // Test regular login
            await shineLogin.LoginWithCredentialsAsync("test@example.com", "password123");
            
            // Wait for login result
            await shineLogin._page.WaitForTimeoutAsync(3000);
            
            // Check if login was successful or error occurred
            if (await shineLogin.IsErrorDisplayedAsync())
            {
                Console.WriteLine($"Login failed: {await shineLogin.GetErrorMessageAsync()}");
            }
            else if (await shineLogin.IsLoginSuccessfulAsync())
            {
                Console.WriteLine("Login successful!");
            }
            
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }
}
