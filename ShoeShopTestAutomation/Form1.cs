using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using excel = Microsoft.Office.Interop.Excel;


namespace ShoeShopTestAutomation
{
    public partial class Form1 : Form
    {
        private IWebDriver driver;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://localhost:44322/");
            // chọn đăng nhập 
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            driver.FindElement(By.Id("userMail")).SendKeys(" ");
            driver.FindElement(By.Id("password")).SendKeys(" ");
            Thread.Sleep(1000);
            driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string filePath = @"D:\excel test\Data test";
            excel.Application excelApp = new excel.Application();
            excel.Workbook workbook = excelApp.Workbooks.Open(filePath);
            excel._Worksheet worksheet = workbook.Sheets[1]; // Chọn sheet đầu tiên
            excel.Range range = worksheet.UsedRange;


            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--incognito"); // Chế độ ẩn danh
            IWebDriver driver = new ChromeDriver();

            for (int row = 2; row <= range.Rows.Count; row++) // Bỏ qua hàng tiêu đề
            {
                object cellValue = range.Cells[row, 1].Value; // Lấy giá trị từ Excel
                string username = cellValue != null ? cellValue.ToString().Trim() : "";
                object passwordValue = range.Cells[row, 2].Value;
                string password = passwordValue != null ? passwordValue.ToString().Trim() : "";



                driver.Navigate().GoToUrl("https://localhost:44322"); // mở wed đăng nhập 
                Thread.Sleep(1000);
                driver.FindElement(By.XPath("//a[contains(text(), 'Signup') or contains(text(), 'Login')]")).Click();
                driver.FindElement(By.CssSelector("input[data-qa='login-email']")).SendKeys(username);
                Thread.Sleep(1000);
                driver.FindElement(By.CssSelector("input[data-qa='login-password']")).SendKeys(password);
                Thread.Sleep(1000);
                driver.FindElement(By.CssSelector("button[data-qa='login-button']")).Click();

                bool isInfoButtonDisplayed = driver.FindElements(By.LinkText("Quản lý thông tin")).Count > 0;

                string result = isInfoButtonDisplayed ? "PASS" : "FAIL";

                Console.WriteLine($"Kết quả đăng nhập: {result}");


                worksheet.Cells[row, 3] = result; // Ghi kết quả vào cột 3

                Console.WriteLine($"Đăng nhập: {username} - {result}");

                // Kiểm tra nếu trang có hiển thị thông báo lỗi khi bỏ trống email/mật khẩu
                var errorMessages = driver.FindElements(By.CssSelector("span.field-validation-error"));

                if (errorMessages.Count > 0)
                {
                    string errorText = errorMessages[0].Text; // Lấy nội dung lỗi đầu tiên
                    worksheet.Cells[row, 3] = "FAIL - " + errorText;
                    Console.WriteLine($"Lỗi nhập liệu: {username} - {errorText}");
                }
                var logoutButtons = driver.FindElements(By.LinkText("ĐĂNG XUẤT"));
                if (logoutButtons.Count > 0)
                {
                    logoutButtons[0].Click(); // Đăng xuất trước
                    Thread.Sleep(1000); // Chờ trang tải lại
                }
            }
            // Lưu và đóng Excel
            workbook.Save();
            workbook.Close();
            excelApp.Quit();

            // Giải phóng bộ nhớ
            Marshal.ReleaseComObject(worksheet);
            Marshal.ReleaseComObject(workbook);
            Marshal.ReleaseComObject(excelApp);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string filePath = @"D:\excel test\Data test";
            excel.Application excelApp = new excel.Application();
            excel.Workbook workbook = excelApp.Workbooks.Open(filePath);
            excel._Worksheet worksheet = workbook.Sheets[2]; // Chọn sheet thứ 2 
            excel.Range range = worksheet.UsedRange;

            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--incognito"); // Chế độ ẩn danh
            IWebDriver driver = new ChromeDriver();

            for (int row = 2; row <= range.Rows.Count; row++) // Bỏ qua hàng tiêu đề
            {
                object hotenValue = range.Cells[row, 1].Value;
                string Hoten = hotenValue != null ? hotenValue.ToString().Trim() : "";

                object emailValue = range.Cells[row, 2].Value;
                string Email = emailValue != null ? emailValue.ToString().Trim() : "";

                object dienthoaiValue = range.Cells[row, 3].Value;
                string Dienthoai = dienthoaiValue != null ? dienthoaiValue.ToString().Trim() : "";

                object matkhauValue = range.Cells[row, 4].Value;
                string Matkhau = matkhauValue != null ? matkhauValue.ToString().Trim() : "";

                object diachiValue = range.Cells[row, 5].Value;
                string Diachi = diachiValue != null ? diachiValue.ToString().Trim() : "";


                driver.Navigate().GoToUrl("https://localhost:44322");
                Thread.Sleep(1000);
                driver.FindElement(By.LinkText("Đăng ký")).Click();
                Thread.Sleep(1000);
                driver.FindElement(By.Id("Hoten")).SendKeys(Hoten);
                Thread.Sleep(1000);
                driver.FindElement(By.Id("Email")).SendKeys(Email);
                Thread.Sleep(1000);
                driver.FindElement(By.Id("Dienthoai")).SendKeys(Dienthoai);
                Thread.Sleep(1000);
                driver.FindElement(By.Id("Matkhau")).SendKeys(Matkhau);
                Thread.Sleep(1000);
                driver.FindElement(By.Id("Diachi")).SendKeys(Diachi);
                Thread.Sleep(1000);
                driver.FindElement(By.XPath("//input[@value='Đăng ký']")).Click(); // Click vào nút đăng ký

                // Kiểm tra nếu có thông báo lỗi đăng nhập
                var errorMessages = driver.FindElements(By.ClassName("field-validation-error"));

                if (errorMessages.Count > 0)
                {
                    string errorText = errorMessages[0].Text; // Lấy nội dung lỗi đầu tiên
                    worksheet.Cells[row, 6] = "FAIL";
                    Console.WriteLine($"Lỗi nhập liệu: Họ tên: {Hoten}, Email: {Email}, Điện thoại: {Dienthoai}, Mật khẩu: {Matkhau}, Địa chỉ: {Diachi} - FAIL ");

                }
                else
                {
                    worksheet.Cells[row, 6] = "PASS";
                    Console.WriteLine($"Lỗi nhập liệu: Họ tên: {Hoten}, Email: {Email}, Điện thoại: {Dienthoai}, Mật khẩu: {Matkhau}, Địa chỉ: {Diachi} - PASS");
                }
                // Lưu và đóng Excel
                workbook.Save();
            }

        }

        private void search(object sender, EventArgs e)
        {
            string filePath = @"D:\excel test\Data test";
            excel.Application excelApp = new excel.Application();
            excel.Workbook workbook = excelApp.Workbooks.Open(filePath);
            excel._Worksheet worksheet = workbook.Sheets[3];
            excel.Range range = worksheet.UsedRange;

            for (int row = 2; row <= range.Rows.Count; row++)
            {
                // Khởi tạo lại trình duyệt cho mỗi lần chạy
                ChromeOptions options = new ChromeOptions();
                options.AddArgument("--incognito");
                IWebDriver driver = new ChromeDriver();

                try
                {
                    object searchValue = range.Cells[row, 1]?.Value; // Lấy giá trị từ ô
                    string search = searchValue != null ? searchValue.ToString().Trim() : "";

                    // Vẫn tiếp tục chạy dù dữ liệu null, nhưng sẽ log riêng
                    driver.Navigate().GoToUrl("https://localhost:44322");
                    Thread.Sleep(1000);

                    driver.FindElement(By.LinkText("Đăng nhập")).Click();
                    driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
                    driver.FindElement(By.Id("password")).SendKeys("nhan1");
                    Thread.Sleep(1000);
                    driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();

                    driver.FindElement(By.XPath("//a[@href='/Sanpham/Index' and @title='btn-link']")).Click();
                    Thread.Sleep(1000);

                    IWebElement searchBox = driver.FindElement(By.Id("searchInput1"));
                    searchBox.SendKeys(search);
                    Thread.Sleep(2000);
                    driver.FindElement(By.XPath("/html/body/div[2]/div[1]/div/form/button[1]")).Click();
                    Thread.Sleep(1000);

                    var images = driver.FindElements(By.XPath("//img[@src='/HinhanhSP/GIÀY 27.png' and @alt='Giày Adidas X2025']"));
                    if (images.Count > 0)
                    {
                        worksheet.Cells[row, 2] = "PASS";
                        Console.WriteLine("Hình ảnh xuất hiện - PASS");
                    }
                    else
                    {
                        worksheet.Cells[row, 2] = "FAIL";
                        Console.WriteLine("Hình ảnh không xuất hiện - FAIL");
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi xảy ra ở dòng " + row + ": " + ex.Message);
                }
                finally
                {
                    driver.Quit();
                }

                workbook.Save();
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            string filePath = @"D:\excel test\Data test";
            excel.Application excelApp = new excel.Application();
            excel.Workbook workbook = excelApp.Workbooks.Open(filePath);
            excel._Worksheet worksheet = workbook.Sheets[4];
            excel.Range range = worksheet.UsedRange;

            for (int row = 2; row <= range.Rows.Count; row++)
            {
                // Khởi tạo lại trình duyệt cho mỗi lần chạy
                ChromeOptions options = new ChromeOptions();
                options.AddArgument("--incognito");
                IWebDriver driver = new ChromeDriver();

                
                object NHValue = range.Cells[row, 1]?.Value; // Lấy giá trị từ ô
                string NH = NHValue != null ? NHValue.ToString().Trim() : "";
                driver.Navigate().GoToUrl("https://localhost:44322/Admin/Hangsanxuats");
                Thread.Sleep(1000);
                driver.FindElement(By.XPath("//a[@href='/Admin/Hangsanxuats/Create']")).Click();
                Thread.Sleep(1000);
                var nameInput = driver.FindElement(By.Id("Tenhang"));
                nameInput.SendKeys(NH);
                var createButton = driver.FindElement(By.CssSelector("input[type='submit']"));
                createButton.Click();
                Thread.Sleep(2000);

                
                driver.Navigate().GoToUrl("https://localhost:44322/Home/Index");
                Thread.Sleep(4000); // Chờ trang tải

                // Kiểm tra nếu "Predator" xuất hiện trên trang chủ
                bool isDisplayed = driver.PageSource.Contains(NH);

                // Xác định hàng cuối cùng để ghi kết quả vào cột B
                int lastRow = worksheet.Cells[worksheet.Rows.Count, 1].End(excel.XlDirection.xlUp).Row + 1;

                if (isDisplayed)
                {
                    worksheet.Cells[lastRow, 2] = "PASS";
                    Console.WriteLine("Predator xuất hiện trên trang chủ - PASS");
                }
                else
                {
                    worksheet.Cells[lastRow, 2] = "FAIL";
                    Console.WriteLine("Predator KHÔNG xuất hiện trên trang chủ - FAIL");
                }

                // Lưu file Excel
                workbook.Save();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string filePath = @"D:\excel test\Data test";
            excel.Application excelApp = new excel.Application();
            excel.Workbook workbook = excelApp.Workbooks.Open(filePath);
            excel._Worksheet worksheet = workbook.Sheets[5];
            excel.Range range = worksheet.UsedRange;

            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--incognito"); // Chế độ ẩn danh
            IWebDriver driver = new ChromeDriver();

            for (int row = 2; row <= range.Rows.Count; row++) // Bỏ qua hàng tiêu đề
            {
                object hotenValue = range.Cells[row, 1].Value;
                string Hoten = hotenValue != null ? hotenValue.ToString().Trim() : "";

                object emailValue = range.Cells[row, 2].Value;
                string Email = emailValue != null ? emailValue.ToString().Trim() : "";

                object dienthoaiValue = range.Cells[row, 3].Value;
                string Dienthoai = dienthoaiValue != null ? dienthoaiValue.ToString().Trim() : "";

                object matkhauValue = range.Cells[row, 4].Value;
                string Matkhau = matkhauValue != null ? matkhauValue.ToString().Trim() : "";

                object diachiValue = range.Cells[row, 5].Value;
                string Diachi = diachiValue != null ? diachiValue.ToString().Trim() : "";


                driver.Navigate().GoToUrl("https://localhost:44322/Admin/Nguoidungs");
                Thread.Sleep(1000);
                driver.FindElement(By.XPath("/html/body/div/div[2]/main/div/a")).Click();
                Thread.Sleep(1000);
                driver.FindElement(By.Id("Hoten")).SendKeys(Hoten);
                Thread.Sleep(1000);
                driver.FindElement(By.Id("Email")).SendKeys(Email);
                Thread.Sleep(1000);
                driver.FindElement(By.Id("Dienthoai")).SendKeys(Dienthoai);
                Thread.Sleep(1000);
                driver.FindElement(By.Id("Matkhau")).SendKeys(Matkhau);
                Thread.Sleep(1000);
                driver.FindElement(By.Id("Diachi")).SendKeys(Diachi);
                Thread.Sleep(1000);
                driver.FindElement(By.XPath("/html/body/div/div[2]/main/div/form/div/div[7]/div/input")).Click(); 

                string currentUrl = driver.Url;

                // Kiểm tra nếu trang hiện tại đúng là trang cần kiểm tra
                if (currentUrl == "https://localhost:44322/Admin/Nguoidungs")
                {
                    worksheet.Cells[row, 6] = "PASS";
                }
                else
                {
                    worksheet.Cells[row, 6] = "FAIL";
                }
                // Lưu và đóng Excel
                workbook.Save();
            }
        }
    }
}

