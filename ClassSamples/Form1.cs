namespace ClassSamples
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ButtonAnimalInstanceCreate_Click(object sender, EventArgs e)
        {
            Animal cat = new Animal();  // catという名前のAnimalクラスのインスタンス生成
            Animal dog = new Animal();  // dogという名前のAnimalクラスのインスタンス生成

            // catインスタンスに具体的な値を設定
            cat.name = "ネコ";
            cat.color = "白";
            // catインスタンスの値をテキストボックスに表示
            textBoxName1.Text = cat.name;
            textBoxColor1.Text = cat.color;
            textBoxSing1.Text = cat.Sing();

            // dogインスタンスに具体的な値を設定
            dog.name = "イヌ";
            dog.color = "茶";
            // dogインスタンスの値をテキストボックスに表示
            textBoxName2.Text = dog.name;
            textBoxColor2.Text = dog.color;
            textBoxSing2.Text = dog.Sing();

        }
    }
}
