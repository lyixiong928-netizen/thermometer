namespace thermometer
{
    public partial class Form1 : Form
    {
        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        public Form1()
        {
            InitializeComponent();
            
            // Create a console window to see Console.WriteLine output
            AllocConsole();
            Console.WriteLine("=== Thermometer Debug Console ===");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TxtInput.MaxLength = 4;  // 增加到4位數以容納負數符號
            TxtAns.ReadOnly = true;  // 設為唯讀不能輸入
            TxtInput.TabIndex = 0;   // 設為第一個停駐焦點

            // Debug output to show TxtInput properties
            Console.WriteLine($"TxtInput.Name: {TxtInput.Name}");
            Console.WriteLine($"TxtInput.Size: {TxtInput.Size}");
            Console.WriteLine($"TxtInput.TabIndex: {TxtInput.TabIndex}");
            Console.WriteLine($"TxtInput.Font: {TxtInput.Font}");
            Console.WriteLine($"TxtInput.Location: {TxtInput.Location}");
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                // 檢查輸入是否為空
                if (string.IsNullOrWhiteSpace(TxtInput.Text))
                {
                    ShowError("請輸入攝氏溫度！");
                    TxtInput.Focus();
                    return;
                }

                // 嘗試將字串轉換為double
                if (!double.TryParse(TxtInput.Text.Trim(), out double degreeC))
                {
                    ShowError("請輸入有效的數字！");
                    TxtInput.SelectAll();
                    TxtInput.Focus();
                    return;
                }

                // 檢查溫度範圍是否合理 (絕對零度 -273.15°C 到極高溫 1000°C)
                if (degreeC < -273.15)
                {
                    ShowError("溫度不能低於絕對零度 (-273.15°C)！");
                    TxtInput.SelectAll();
                    TxtInput.Focus();
                    return;
                }

                if (degreeC > 1000)
                {
                    ShowError("溫度不能超過 1000°C！");
                    TxtInput.SelectAll();
                    TxtInput.Focus();
                    return;
                }

                // 計算華氏度數
                double degreeF = degreeC * 9.0 / 5.0 + 32;
                
                // 顯示華氏溫度 (使用 f1 格式保留一位小數)
                TxtAns.Text = degreeF.ToString("f1");
                
                // 將停駐焦點移到TxtInput
                TxtInput.Focus();
                
                // 成功轉換的console輸出
                Console.WriteLine($"? 轉換成功: {degreeC}°C → {degreeF:f1}°F");
                Console.WriteLine($"TxtAns.Text: {TxtAns.Text}");
                
                // 清除之前的錯誤訊息 (如果有的話)
                ClearError();
            }
            catch (OverflowException)
            {
                ShowError("輸入的數字太大或太小！");
                TxtInput.SelectAll();
                TxtInput.Focus();
            }
            catch (Exception ex)
            {
                ShowError($"發生未預期的錯誤: {ex.Message}");
                Console.WriteLine($"? 錯誤: {ex.Message}");
                TxtInput.SelectAll();
                TxtInput.Focus();
            }
        }

        // 顯示錯誤訊息的輔助方法
        private void ShowError(string message)
        {
            TxtAns.Text = "錯誤";
            MessageBox.Show(message, "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Console.WriteLine($"? 輸入錯誤: {message}");
        }

        // 清除錯誤狀態的輔助方法
        private void ClearError()
        {
            // 如果之前顯示錯誤，這裡可以清除錯誤狀態
            // 目前不需要特別處理，因為成功轉換會覆蓋結果
        }
    }
}