import org.openqa.selenium.By;
import org.openqa.selenium.WebDriver;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.chrome.ChromeDriver;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;
import java.time.Duration;

public class ShineLogin {
    private WebDriver driver;
    private WebDriverWait wait;

    public ShineLogin() {
        // Initialize driver (make sure to set chromedriver path)
        System.setProperty("webdriver.chrome.driver", "path/to/chromedriver");
        driver = new ChromeDriver();
        wait = new WebDriverWait(driver, Duration.ofSeconds(10));
    }

    public void navigateToLogin() {
        driver.get("https://www.shine.com/myshine/login/");
        driver.manage().window().maximize();
    }

    public void loginWithCredentials(String email, String password) {
        // Wait for email field and enter email
        WebElement emailField = wait.until(ExpectedConditions.elementToBeClickable(By.id("id_email_login")));
        emailField.clear();
        emailField.sendKeys(email);

        // Enter password
        WebElement passwordField = driver.findElement(By.id("id_password"));
        passwordField.clear();
        passwordField.sendKeys(password);

        // Click login button
        WebElement loginButton = driver.findElement(By.cssSelector(".cls_base_1_pw_login_btn"));
        loginButton.click();
    }

    public void loginWithOTP(String email) {
        // Enter email for OTP login
        WebElement emailField = wait.until(ExpectedConditions.elementToBeClickable(By.id("id_email_login")));
        emailField.clear();
        emailField.sendKeys(email);

        // Click on "Login with OTP" button
        WebElement otpButton = driver.findElement(By.id("id_base_1_request_otp"));
        otpButton.click();
    }

    public void enterOTP(String otp1, String otp2, String otp3, String otp4) {
        // Wait for OTP fields to be visible and enter OTP
        wait.until(ExpectedConditions.elementToBeClickable(By.cssSelector(".cls_otp_input_0")));
        
        WebElement otpField1 = driver.findElement(By.cssSelector(".cls_otp_input_0"));
        WebElement otpField2 = driver.findElement(By.cssSelector(".cls_otp_input_1"));
        WebElement otpField3 = driver.findElement(By.cssSelector(".cls_otp_input_2"));
        WebElement otpField4 = driver.findElement(By.cssSelector(".cls_otp_input_3"));
        
        otpField1.clear();
        otpField1.sendKeys(otp1);
        otpField2.clear();
        otpField2.sendKeys(otp2);
        otpField3.clear();
        otpField3.sendKeys(otp3);
        otpField4.clear();
        otpField4.sendKeys(otp4);

        // Click continue button
        WebElement continueButton = driver.findElement(By.id("id_email_pivot_otp_submit"));
        continueButton.click();
    }

    public void toggleKeepMeSignedIn(boolean keepSignedIn) {
        WebElement keepSignedInCheckbox = driver.findElement(By.id("kmsi"));
        if (keepSignedIn && !keepSignedInCheckbox.isSelected()) {
            keepSignedInCheckbox.click();
        } else if (!keepSignedIn && keepSignedInCheckbox.isSelected()) {
            keepSignedInCheckbox.click();
        }
    }

    public void clickForgotPassword() {
        WebElement forgotPasswordLink = driver.findElement(By.cssSelector(".cls_frgt_pwd"));
        forgotPasswordLink.click();
    }

    public boolean isErrorDisplayed() {
        try {
            WebElement errorElement = driver.findElement(By.cssSelector(".errormsg"));
            return errorElement.isDisplayed() && !errorElement.getText().isEmpty();
        } catch (Exception e) {
            return false;
        }
    }

    public String getErrorMessage() {
        try {
            WebElement errorElement = driver.findElement(By.cssSelector(".errormsg"));
            return errorElement.getText();
        } catch (Exception e) {
            return "";
        }
    }

    public void closeBrowser() {
        if (driver != null) {
            driver.quit();
        }
    }

    // Example usage
    public static void main(String[] args) {
        ShineLogin shineLogin = new ShineLogin();
        
        try {
            shineLogin.navigateToLogin();
            
            // Test regular login
            shineLogin.loginWithCredentials("test@example.com", "password123");
            
            // Wait for login result
            Thread.sleep(3000);
            
            // Check if login was successful or error occurred
            if (shineLogin.isErrorDisplayed()) {
                System.out.println("Login failed: " + shineLogin.getErrorMessage());
            }
            
        } catch (Exception e) {
            e.printStackTrace();
        } finally {
            shineLogin.closeBrowser();
        }
    }
}
