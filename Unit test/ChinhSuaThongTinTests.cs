using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace SeleniumTests
{
    public class ChinhSuaThongTinTests
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private const string BaseUrl = "https://localhost:44322";

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private void DangNhapVaChinhSua()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/User/Dangnhap");
            var emailInput = driver.FindElement(By.Id("userMail"));
            emailInput.Clear();
            emailInput.SendKeys("nhan1@gmail.com");
            var passwordInput = driver.FindElement(By.Id("password"));
            passwordInput.Clear();
            passwordInput.SendKeys("nhan1");
            var btnDangNhap = driver.FindElement(By.CssSelector("input[type='submit'][value='Đăng nhập']"));
            btnDangNhap.Click();
            wait.Until(d => !d.Url.Contains("Dangnhap"));
            Thread.Sleep(2000);
            var linkQuanLy = driver.FindElement(By.CssSelector("a[href='/User/Thongtin']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", linkQuanLy);
            wait.Until(d => d.Url.Contains("/User/Thongtin"));
            Thread.Sleep(2000);
            var linkChinhSua = driver.FindElement(By.CssSelector("a[href='/User/Edit']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", linkChinhSua);
            wait.Until(d => d.Url.Contains("/User/Edit"));
            Thread.Sleep(2000);
        }
        // Test 1: Chỉnh sửa tất cả các trường (bao gồm Họ tên, Email, Điện thoại, Mật khẩu, Địa chỉ)
        [Test]
        public void Test_ChinhSuaTatCa()
        {
            DangNhapVaChinhSua();

            driver.FindElement(By.Id("Hoten")).Clear();
            driver.FindElement(By.Id("Hoten")).SendKeys("Nguyen Van A");

            driver.FindElement(By.Id("Email")).Clear();
            driver.FindElement(By.Id("Email")).SendKeys("nguyenvana@gmail.com");

            driver.FindElement(By.Id("Dienthoai")).Clear();
            driver.FindElement(By.Id("Dienthoai")).SendKeys("0987654321");

            driver.FindElement(By.Id("Matkhau")).Clear();
            driver.FindElement(By.Id("Matkhau")).SendKeys("newpassword");

            driver.FindElement(By.Id("Diachi")).Clear();
            driver.FindElement(By.Id("Diachi")).SendKeys("123 ABC Street");

            var btnLuu = driver.FindElement(By.XPath("//button[text()='Lưu thay đổi']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnLuu);

            wait.Until(d => d.Url.Contains("/User/Thongtin"));
            Thread.Sleep(2000);

            Assert.That(driver.PageSource.Contains("Nguyen Van A"), Is.True, "Chỉnh sửa tất cả các trường thất bại.");
        }

        // Test 2: Chỉ chỉnh sửa Họ tên
        [Test]
        public void Test_ChinhSuaHoTen()
        {
            DangNhapVaChinhSua();

            var hoten = driver.FindElement(By.Id("Hoten"));
            hoten.Clear();
            hoten.SendKeys("Le Thi B");

            var btnLuu = driver.FindElement(By.XPath("//button[text()='Lưu thay đổi']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnLuu);

            wait.Until(d => d.Url.Contains("/User/Thongtin"));
            Thread.Sleep(2000);

            Assert.That(driver.PageSource.Contains("Le Thi B"), Is.True, "Chỉnh sửa Họ tên thất bại.");
        }

        // Test 3: Chỉ chỉnh sửa Email (phải là Gmail)
        [Test]
        public void Test_ChinhSuaEmail()
        {
            DangNhapVaChinhSua();

            var email = driver.FindElement(By.Id("Email"));
            email.Clear();
            string newEmail = "updatedemail@gmail.com";
            email.SendKeys(newEmail);

            var btnLuu = driver.FindElement(By.XPath("//button[text()='Lưu thay đổi']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnLuu);

            wait.Until(d => d.Url.Contains("/User/Thongtin"));
            Thread.Sleep(2000);

            Assert.That(driver.PageSource.Contains(newEmail), Is.True, "Chỉnh sửa Email thất bại.");
        }

        // Test 4: Chỉ chỉnh sửa Điện thoại
        [Test]
        public void Test_ChinhSuaDienThoai()
        {
            DangNhapVaChinhSua();

            var dt = driver.FindElement(By.Id("Dienthoai"));
            dt.Clear();
            string newDt = "0123987654";
            dt.SendKeys(newDt);

            var btnLuu = driver.FindElement(By.XPath("//button[text()='Lưu thay đổi']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnLuu);

            wait.Until(d => d.Url.Contains("/User/Thongtin"));
            Thread.Sleep(2000);

            Assert.That(driver.PageSource.Contains(newDt), Is.True, "Chỉnh sửa Điện thoại thất bại.");
        }

        // Test 5: Chỉ chỉnh sửa Địa chỉ
        [Test]
        public void Test_ChinhSuaDiaChi()
        {
            DangNhapVaChinhSua();

            var diachi = driver.FindElement(By.Id("Diachi"));
            diachi.Clear();
            string newDiaChi = "456 DEF Street";
            diachi.SendKeys(newDiaChi);

            var btnLuu = driver.FindElement(By.XPath("//button[text()='Lưu thay đổi']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnLuu);

            wait.Until(d => d.Url.Contains("/User/Thongtin"));
            Thread.Sleep(2000);

            Assert.That(driver.PageSource.Contains(newDiaChi), Is.True, "Chỉnh sửa Địa chỉ thất bại.");
        }

        // Test 6: Gửi chỉnh sửa mà không thay đổi thông tin
        [Test]
        public void Test_KhongThayDoi()
        {
            DangNhapVaChinhSua();

            var btnLuu = driver.FindElement(By.XPath("//button[text()='Lưu thay đổi']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnLuu);

            wait.Until(d => d.Url.Contains("/User/Thongtin"));
            Thread.Sleep(2000);

            Assert.That(driver.PageSource.Contains("aka@gmail.com"), Is.True, "Gửi chỉnh sửa mà không thay đổi thông tin thất bại.");
        }

        // Test 7: Chỉnh sửa đồng thời Họ tên và Điện thoại
        [Test]
        public void Test_ChinhSuaHoTenVaDienThoai()
        {
            DangNhapVaChinhSua();

            var hoten = driver.FindElement(By.Id("Hoten"));
            hoten.Clear();
            hoten.SendKeys("Tran Van C");

            var dt = driver.FindElement(By.Id("Dienthoai"));
            dt.Clear();
            string newDt = "0999888777";
            dt.SendKeys(newDt);

            var btnLuu = driver.FindElement(By.XPath("//button[text()='Lưu thay đổi']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnLuu);

            wait.Until(d => d.Url.Contains("/User/Thongtin"));
            Thread.Sleep(2000);

            Assert.That(driver.PageSource.Contains("Tran Van C"), Is.True, "Chỉnh sửa Họ tên thất bại.");
            Assert.That(driver.PageSource.Contains(newDt), Is.True, "Chỉnh sửa Điện thoại thất bại.");
        }

        // Test 8: Đăng xuất
        [Test]
        public void Test_DangXuat()
        {
            DangNhapVaChinhSua();
            var btnDangXuat = driver.FindElement(By.CssSelector("a[href='/User/DangXuat']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnDangXuat);
            wait.Until(d => d.Url.Contains("/User/Dangnhap"));
            Thread.Sleep(2000);
            Assert.That(driver.Url.Contains("/User/Dangnhap"), Is.True, "Đăng xuất không thành công.");
        }
        [TearDown]
        public void TearDown()
        {
            driver?.Dispose();
        }
    }
}
