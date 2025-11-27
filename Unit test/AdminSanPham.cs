using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;
using OpenQA.Selenium.Support.UI;
using NUnit.Framework.Internal;

namespace SeleniumTests
{
    public class AdminSanPham
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://localhost:44322/Admin/Home");
        }

        [Test]
        public void Test_SearchProduct() ///tìm kiếm với sp đã có 
        {
            IWebElement searchInput = driver.FindElement(By.Id("searchInput"));
            searchInput.Clear();
            searchInput.SendKeys("Nike Air");

            IWebElement searchButton = driver.FindElement(By.Id("searchButton"));
            searchButton.Click();

            Thread.Sleep(2000);

            var productRows = driver.FindElements(By.XPath("/html/body/div/div[2]/main/div/table/tbody/tr[2]/td[1]"));

            if (productRows.Count > 0)
            {
                Console.WriteLine("✅ Test Passed: Có sản phẩm trong giỏ hàng.");
            }
            else
            {
                Console.WriteLine("❌ Test Failed: Không tìm thấy sản phẩm nào trong giỏ hàng.");
            }

            Assert.IsTrue(productRows.Count > 0, "Không tìm thấy sản phẩm nào");
        }

        [Test]
        public void Test_SearchProduct2() ///tìm kiếm với sp đã chưa có 
        {
            IWebElement searchInput = driver.FindElement(By.Id("searchInput"));
            searchInput.Clear();
            searchInput.SendKeys("Quần áo");
            Thread.Sleep(2000);

            IWebElement searchButton = driver.FindElement(By.Id("searchButton"));
            searchButton.Click();

            Thread.Sleep(2000);

            var productRows = driver.FindElements(By.XPath("/html/body/div/div[2]/main/div/table/tbody/tr[2]/td[1]"));

            if (productRows.Count > 0)
            {
                Console.WriteLine(" Test Passed: Có sản phẩm trong giỏ hàng.");
            }
            else
            {
                Console.WriteLine(" Test Failed: Không tìm thấy sản phẩm nào trong giỏ hàng.");
            }

            Assert.IsTrue(productRows.Count > 0, "Không tìm thấy sản phẩm nào trong giỏ hàng");
        }


        [Test]
        public void Test_AddProduct() ///thêm sp và kiểm tra bên người dùng
        {
            driver.FindElement(By.XPath("//a[contains(text(),'Add')]")).Click();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

            wait.Until(d => d.FindElement(By.Id("Tensp")).Displayed);

            //Them san pham
            driver.FindElement(By.Id("Tensp")).SendKeys("Giày Adidas Test");
            driver.FindElement(By.Id("GiaGoc")).SendKeys("1500000");
            driver.FindElement(By.Id("Giatien")).SendKeys("1200000");
            driver.FindElement(By.Id("GiaSale")).SendKeys("1000000");
            driver.FindElement(By.Id("Sale")).Click();
            driver.FindElement(By.Id("Soluong")).SendKeys("10");
            driver.FindElement(By.Id("Mota")).SendKeys("Giày Adidas mẫu");
            driver.FindElement(By.Id("Kichco")).SendKeys("42");
            driver.FindElement(By.Id("Sanphammoi")).Click();
            driver.FindElement(By.Id("Mausac")).SendKeys("Đen");

            SelectElement selectHang = new SelectElement(driver.FindElement(By.Id("Mahang")));
            selectHang.SelectByIndex(1);

            SelectElement selectKieu = new SelectElement(driver.FindElement(By.Id("Makieudang")));
            selectKieu.SelectByIndex(1);

            driver.FindElement(By.XPath("//input[@type='submit' and @value='Create']")).Click();

            wait.Until(d => d.Url.Contains("Admin/Home"));

            //Kiem tra o trang nguoi dung
            driver.Navigate().GoToUrl("https://localhost:44322/Sanpham/Index");
            IWebElement searchBox = driver.FindElement(By.Id("searchInput1"));
            searchBox.SendKeys("Giày Adidas Test");
            IWebElement searchButton = driver.FindElement(By.Id("searchButton1"));
            searchButton.Click();

            Thread.Sleep(2000);

            IWebElement productElement = driver.FindElement(By.XPath("//h3[contains(text(), 'Giày Adidas Test')]"));


            Assert.IsTrue(productElement.Displayed, "Sản phẩm không xuất hiện trên trang!");
            driver.Quit();
        }
        
        [Test]
        public void Test_DeleteProduct() //xóa sp 
        {
            driver.Navigate().GoToUrl("https://localhost:44322/Admin/Home");

            Thread.Sleep(2000);

            var deleteButtons = driver.FindElements(By.XPath("//a[contains(text(), 'Xoá')]"));
            Assert.IsTrue(deleteButtons.Count > 0, "Không có sản phẩm nào để xóa.");

            deleteButtons[0].Click();

            Thread.Sleep(3000);

            var deleteConfirmButton = driver.FindElement(By.XPath("//input[@type='submit' and @value='Delete']"));
            deleteConfirmButton.Click();

            Thread.Sleep(2000);

            Assert.IsTrue(driver.Url.Contains("Admin/Home"), "Xóa sản phẩm không thành công!");
        }

        [Test]
        public void Test_EditProduct()
        {
            driver.Navigate().GoToUrl("https://localhost:44322/Admin/Home");
            Thread.Sleep(2000);

            var editButton = driver.FindElement(By.XPath("//a[contains(text(),'Sửa')]"));
            editButton.Click();
            Thread.Sleep(2000);

            var productNameInput = driver.FindElement(By.Id("Tensp"));
            string newProductName = "Giày Adidas X2025";
            productNameInput.Clear();
            productNameInput.SendKeys(newProductName);

            var saveButton = driver.FindElement(By.XPath("//input[@type='submit' and @value='Save']"));
            saveButton.Click();
            Thread.Sleep(2000);

            var updatedProduct = driver.FindElements(By.XPath($"//table//tr/td[contains(text(),'{newProductName}')]"));
            Assert.IsTrue(updatedProduct.Count > 0, "Sản phẩm chưa được cập nhật!");
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}
