using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace WindowsFormsApplication6
{
    public partial class Form1 : Form
    {
        WindowsMediaPlayer player = new WindowsMediaPlayer();
        public Form1()
        {
            InitializeComponent();
        }

        private void اصفهانToolStripMenuItem_Click(object sender, EventArgs e)
        {
            esf.Checked = true;
            teh.Checked = false;
            tab.Checked = false;
            ghaz.Checked = false;
            pictureBox1.ImageLocation = "1.jpg";
            pictureBox2.ImageLocation = "2.jpg";
            pictureBox3.ImageLocation = "3.jpg";
            pictureBox4.ImageLocation = "4.jpg";
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            button1.Visible = false;
            label7.Visible = false;
            label5.Visible = false;
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            pictureBox7.Visible = false;
            label6.Visible = false;
            if (esf.Checked == true)
            {
                label1.Text = "پل خاجو";
                label2.Text = "سیوسه پل";
                label3.Text = "عمارت عالی قاپو";
                label4.Text = "کاخ هشت بهشت";
            }
   
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void tab_Click(object sender, EventArgs e)
        {
            esf.Checked = false;
            teh.Checked = false;
            tab.Checked = true;
            ghaz.Checked = false;
            label5.Visible = false;
            label6.Visible = false;
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            button1.Visible = false;
            label7.Visible = false;
            pictureBox1.ImageLocation = "11.jpg";
            pictureBox2.ImageLocation = "12.jpg";
            pictureBox3.ImageLocation = "13.jpg";
            pictureBox4.ImageLocation = "14.jpg";
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox7.Visible = false;
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            if (tab.Checked == true)
            {
                label1.Text = "برج خلعت پوشان";
                label2.Text = "مقبره‌­الشعرا";
                label3.Text = "برج اتشنانی";
                label4.Text = "مقبره دوکمال";
            }
        }

        private void ghaz_Click(object sender, EventArgs e)
        {
            esf.Checked = false;
            teh.Checked = false;
            tab.Checked = false;
            ghaz.Checked = true;
            pictureBox1.ImageLocation = "5.jpg";
            pictureBox2.ImageLocation = "7.jpg";
            pictureBox3.ImageLocation = "8.jpg";
            pictureBox4.ImageLocation = "9.jpg";
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            button1.Visible = false;
            label7.Visible = false;
            label5.Visible = false;
            label6.Visible = false;
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            pictureBox7.Visible = false;
            if (ghaz.Checked == true)
            {
                label1.Text = "امام زاده شاهزاده حسین";
                label2.Text = "کلیسای کانتور";
                label3.Text = "کاخ چهلستون";
                label4.Text = "موزه دکتر صالحی";
            }
        }

        private void teh_Click(object sender, EventArgs e)
        {
            esf.Checked = false;
            teh.Checked = true;
            tab.Checked = false;
            ghaz.Checked =false;
            pictureBox1.ImageLocation = "17.jpg";
            pictureBox2.ImageLocation = "18.jpg";
            pictureBox3.ImageLocation = "19.jpg";
            pictureBox4.ImageLocation = "21.jpg";
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            button1.Visible = false;
            label7.Visible = false;
            label5.Visible = false;
            label6.Visible = false;
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            pictureBox7.Visible = false;
            if (teh.Checked == true)
            {
                label1.Text = "موزه ابگینه";
                label2.Text = "کاخ سعداباد";
                label3.Text = "کاخ نیاوران";
                label4.Text = "برج طغرل";
            }
        }

        private void رنگزمیننهToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            this.BackColor = colorDialog1.Color;
        }

        private void فونتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowDialog();
            label1.Font = fontDialog1.Font;
            label2.Font = fontDialog1.Font;
            label3.Font = fontDialog1.Font;
            label4.Font = fontDialog1.Font;
            label5.Font = fontDialog1.Font;

        }

        private void خروجToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void khaz_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.LightBlue;
            sorkh.Checked = false;
            khaz.Checked = true;
            khalij.Checked = false;
            oman.Checked = false;
            pictureBox1.ImageLocation = "23.jpg";
            pictureBox2.ImageLocation = "24.jpg";
            pictureBox3.ImageLocation = "25.jpg";
            pictureBox4.ImageLocation = "26.jpg";
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            button1.Visible = false;
            label7.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label6.Visible = false;
            pictureBox7.Visible = false;
            if (khaz.Checked == true)
            {
                label5.Visible = true;
                label5.Text = "دریای خزر";
            }
        }

        private void sorkh_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Pink;
            sorkh.Checked = true;
            khaz.Checked = false;
            khalij.Checked = false;
            oman.Checked = false;
            pictureBox1.ImageLocation = "27.jpg";
            pictureBox2.ImageLocation = "28.jpg";
            pictureBox3.ImageLocation = "29.jpg";
            pictureBox4.ImageLocation = "30.jpg";
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            button1.Visible = false;
            label7.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label6.Visible = false;
            pictureBox7.Visible = false;
            if (sorkh.Checked == true)
            {
                label5.Visible = true;
                label5.Text = "دریای سرخ";
            }
        }

        private void khalij_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.LightBlue;
            sorkh.Checked = false;
            khaz.Checked = false;
            khalij.Checked = true;
            oman.Checked = false;
            pictureBox1.ImageLocation = "31.jpg";
            pictureBox2.ImageLocation = "32.jpg";
            pictureBox3.ImageLocation = "33.jpg";
            pictureBox4.ImageLocation = "34.jpg";
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            button1.Visible = false;
            label7.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label6.Visible = false;
            pictureBox7.Visible = false;
            if (khalij.Checked == true)
            {
                label5.Visible = true;
                label5.Text = "خلیج فارس";
            }
        }

        private void oman_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.LightBlue;
            sorkh.Checked = false;
            khaz.Checked = false;
            khalij.Checked = false;
            oman.Checked = true;
            pictureBox1.ImageLocation = "40.jpg";
            pictureBox2.ImageLocation = "41.jpg";
            pictureBox3.ImageLocation = "42.jpg";
            pictureBox4.ImageLocation = "43.jpg";
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            button1.Visible = false;
            label7.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label6.Visible = false;
            pictureBox7.Visible = false;
            if (oman.Checked == true)
            {
                label5.Visible = true;
                label5.Text = "دریای عمان";
            }
        }

        private void کوهToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Green;
            lefor.Checked = false;
            abr.Checked = false;
            elmistan.Checked = true;
            pictureBox1.ImageLocation = "44.jpeg";
            pictureBox2.ImageLocation = "45.jpg";
            pictureBox3.ImageLocation = "46.jpg";
            pictureBox4.ImageLocation = "47.jpeg";
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            button1.Visible = false;
            label7.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label6.Visible = false;
            pictureBox7.Visible = false;
            if (elmistan.Checked == true)
            {
                label5.Visible = true;
                label5.Text = "جنگل المیستان";
            }
        }

        private void جنگللفورToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Green;
            lefor.Checked = true;
            abr.Checked = false;
            elmistan.Checked = false;
            pictureBox1.ImageLocation = "48.jpg";
            pictureBox2.ImageLocation = "50.jpg";
            pictureBox3.ImageLocation = "53.jpg";
            pictureBox4.ImageLocation = "55.jpg";
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            button1.Visible = false;
            label7.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            pictureBox7.Visible = false;
            label6.Visible = false;
            if (lefor.Checked == true)
            {
                label5.Visible = true;
                label5.Text = "جنگل لفور";
            }
        }

        private void abr_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Green;
            lefor.Checked = false;
            abr.Checked = true;
            elmistan.Checked = false;
            pictureBox1.ImageLocation = "57.jpg";
            pictureBox2.ImageLocation = "58.jpg";
            pictureBox3.ImageLocation = "59.jpg";
            pictureBox4.ImageLocation = "60.jpg";
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            button1.Visible = false;
            label7.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label6.Visible = false;
            pictureBox7.Visible = false;
            if (abr.Checked == true)
            {
                label5.Visible = true;
                label5.Text = "جنگل ابر";
            }
        }

        private void رنگکادرToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            label5.ForeColor = colorDialog1.Color;
            label4.ForeColor = colorDialog1.Color;
            label3.ForeColor = colorDialog1.Color;
            label2.ForeColor = colorDialog1.Color;
            label1.ForeColor = colorDialog1.Color;
        }

        private void بناهایتاریخیToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void دماوندToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.RosyBrown;
            dam.Checked = true;
            merikh.Checked = false;
            sab.Checked = false;
            bin.Checked = false;
            zard.Checked = false;
            button1.Visible = false;
            label7.Visible = false;
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            pictureBox3.Visible = false;
            pictureBox4.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = true;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            pictureBox7.Visible = false;
            pictureBox5.ImageLocation = "61.jpg";
            pictureBox6.ImageLocation="62.jpg";
            if (dam.Checked == true)
                label6.Text = "کوه دماوند";


        }

        private void sab_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.RosyBrown;
            dam.Checked = false;
            merikh.Checked = false;
            sab.Checked =true;
            bin.Checked = false;
            zard.Checked = false;
            button1.Visible = false;
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            pictureBox3.Visible = false;
            pictureBox4.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = true;
            label7.Visible = false;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            pictureBox7.Visible = false;
            pictureBox5.ImageLocation = "63.jpg";
            pictureBox6.ImageLocation = "64.jpg";
            if (sab.Checked == true)
                label6.Text = "کوه سبلان";
        }

        private void merikh_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.RosyBrown;
            dam.Checked = false;
            merikh.Checked = true;
            sab.Checked = false;
            bin.Checked = false;
            zard.Checked = false;
            button1.Visible = false;
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            pictureBox3.Visible = false;
            pictureBox4.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = true;
            label7.Visible = false;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            pictureBox7.Visible = false;
            pictureBox5.ImageLocation = "65.jpg";
            pictureBox6.ImageLocation = "66.jpg";
            if (merikh.Checked == true)
                label6.Text = "کوه های مریخی";
        }

        private void bin_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.RosyBrown;
            dam.Checked = false;
            merikh.Checked = false;
            sab.Checked = false;
            bin.Checked = true;
            zard.Checked = false;
            button1.Visible = false;
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            pictureBox3.Visible = false;
            pictureBox4.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = true;
            label7.Visible = false;
            pictureBox7.Visible = false;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            pictureBox5.ImageLocation = "69.jpg";
            pictureBox6.ImageLocation = "71.jpg";
            if (bin.Checked == true)
                label6.Text = "کوه بینالود";
        }

        private void zard_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.RosyBrown;
            dam.Checked = false;
            merikh.Checked = false;
            sab.Checked = false;
            bin.Checked = false;
            zard.Checked = true;
            button1.Visible = false;
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            pictureBox3.Visible = false;
            pictureBox4.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = true;
            label7.Visible = false;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            pictureBox7.Visible = false;
            pictureBox5.ImageLocation = "67.jpg";
            pictureBox6.ImageLocation = "68.jpg";
            if (zard.Checked == true)
                label6.Text = "زرد کوه";
        }

        private void پخشموزیکToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player.URL = ("sorod.wav");
            player.controls.play();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void توقفموزیکToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player.controls.pause();
        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
         
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if((esf.Checked == true)||(ghaz.Checked == true)||(tab.Checked == true)||(teh.Checked == true))
            {
                pictureBox5.Visible = false;
                label7.Visible = false;
                pictureBox1.Visible = true;
                pictureBox2.Visible = true;
                pictureBox3.Visible = true;
                pictureBox4.Visible = true;
                label1.Visible = true;
                label2.Visible = true;
                label3.Visible = true;
                label4.Visible = true;
                button1.Visible = false;
                pictureBox7.Visible = false;
            }
        }

        private void pictureBox1_MouseHover(object sender, EventArgs e)
        {
   
        }

        private void pictureBox3_MouseHover(object sender, EventArgs e)
        {

        }

        private void pictureBox2_MouseHover(object sender, EventArgs e)
        {

        }

        private void pictureBox4_MouseHover(object sender, EventArgs e)
        {

        }

        private void pictureBox4_MouseClick(object sender, MouseEventArgs e)
        {
            if (esf.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "4.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "کاخ هشت بهشت در میان باغ بلبل ، داخل مجموعه دولتخانه دوره صفوی در زمان، حکومت شاه سلیمان (در نیمه دوم قرن ۱۱ هجری قمری) ساخته شده است . موقعیت ممتاز باغ و عمارت هشت بهشت به گونه ای بوده که ورودی های باغ ، از کلیه اضلاع آن انجام می گرفته است . در جنوب باغ هشت بهشت در زمان شاه سلطان حسین ، مجموعه مدرسه و کاروان سرا و بازارچه احداث گردیده است .نام هشت بهشت عمدتاً در اصطلاح زمان خود ، به معنای هشتی یا ورودی بهشت بوده است . عمارت هشت بهشت در دو طبقه و بر روی یک کرسی با ازاره سنگی ساخته شده و ترکیب، احجام و فضاهای معماری به گونه ای ماهرانه و متناسب انجام گرفته است .";
            }
            if (teh.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "21.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "برج طغرل یکی از اماکن تاریخی تهران است که در شهر ری واقع شده و متعلق به دوران سلجوقیان است. ارتفاع برج بدون احتساب گنبدی که دیگر اثری از آن باقی نمانده، ۲۰ متر است. برخی کارشناسان عقیده دارند ساختار این بنا به شکلی است که احتمالا در گذشته به منظور تشخیص زمان از آن استفاده می‌شد. شکل ظاهری بنا که شبیه به عقربه‌های ساعت است می‌تواند به نوعی این ادعا را اثبات کند. اما درمورد شخصی که در زیر این برج دفن است اختلاف نظرهایی وجود دارد. برخی عقیده دارند اینجا آرامگاه طغرل بیک سلجوقی، اولین سلطان و موسس سلسله سلجوقی است. عده‌ای دیگر نیز عقیده دارند این برج محل دفن خلیل سلطان، فرزند تیمور لنگ و همسر او، شادالملک است.";
            }
            if (tab.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "14.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "شیخ کمال‌الدین مسعود خجندی، شاعر قرن ۸ هجری، در راه بازگشت خود از زیارت حج به خجند ِ تاجیکستان تصمیم گرفت در شهر تبریز بماند و همان‌جا زندگی کند. این زمان مقارن بود با حکمرانی سلطان حسین جلایری که از ارادتمندان شیخ کمال‌الدین بود. سلطان برای عرض ارادت باغچه و خانقاهی به او پیشکش کرد. شیخ کمال‌الدین تا آخر عمرش در همین باغ اقامتگاه داشت و پس از مرگ نیز در همان‌جا به خاک سپرده شد. بعد از آن زمان، در دوران صفویه، بسیاری دیگر از هنرمندان و عارفان نامی نیز در همین باغ و در نزدیکی شیخ کمال‌الدین خجندی دفن شدند. ازجمله‌ی این هنرمندان کمال‌الدین بهزاد نگارگر بزرگ مکتب هرات است. به همین دلیل این باغچه را مقبره‌ی دو کمال نامیده‌اند.";
            }
            if (ghaz.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "9.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "موزه دکتر علی اکبر صالحی با ۶۵۰ متر مربع مساحت، در شبستان حیاط شترخان سعدالسلطنه قرار دارد و محل نگهداری هدایای دکتر صالحی است. این مجموعه ارزشمند که از دیدنی های قزوین به شمار می‌رود، طی تصدی‌گری وزارت امور خارجه و سازمان انرژی اتمی از سوی سران ۱۵۰ کشور از پنج قاره به دکتر علی‌اکبر صالحی هدیه داده‌ شده‌اند. علاوه بر ۴۰۰ قطعه نفیس، مجموعه موزه دو هزار جلد کتاب و پایان‌نامه را که توسط دکتر صالحی اهدا شده‌اند، در خود جای می‌دهد. برخی از اشیای حاضر در موزه شامل شمشیر ذوالفقار، صنایع دستی، نشان و مدال‌های ارزشمند، تابلوهای نقاشی و تابلو فرش، ساعت، لوازم زینتی از ۵۰ کشور دنیا، تابلوهای نفیس و... می‌شود.";
            }
          

        }

        private void pictureBox2_MouseClick(object sender, MouseEventArgs e)
        {
            if (esf.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "2.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "زمانی که اصفهان به عنوان مرکز حکومت دولت صفویه انتخاب می گردد ، جهت گسترش شهر به طرف جنوب متمایل می شود . و عنصر مهم شهرسازی در آن طرح ، محور چهار باغ بوده که از دروازه دولت به سوی جنوب احداث می گردد و حدود شش کیلومتر طول آن بوده است . این خیابان الزاماً از رودخانه عبور می نماید و بدین جهت معماران آن زمان، پل الهوردیخان را که به سی و سه پل معروف می باشد بر روی ، زاینده رود و منطبق بر محور چهارباغ ایجاد می نمایند .زمان احداث پل درحد فاصل سالهای ۱۰۰۸ تا۱۰۱۱ هجری قمری بوده و طول آن سیصد متر و عرض آن ۱۴ متر می باشد . این پل از معماری بسیار زیبا و متناسب برخوردار است .";
            }
            if (teh.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "18.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "مجموعه کاخ موزه سعدآباد یکی دیگر از کاخ‌های زیبا و مشهور تهران است که در شمال این شهر واقع شده است. این مجموعه ۳۰۰ هکتار وسعت دارد و توسط پادشاهان قاجار و پهلوی مورد استفاده قرار می‌گرفت. کاخ سعدآباد شامل ۱۸۰ هکتار جنگل طبیعی، چندین کاخ و عمارت، قنات، باغ، گلخانه و خیابان است. از جمله معروف‌ترین بخش‌های دیدنی مجموعه کاخ سعدآباد می‌توان به این بخش‌ها اشاره کرد: کاخ سبز، کاخ سفید (موزه ملت)، موزه آب (دفتر رییس تشریفات کاخ)، موزه برادران امیدوار (کالسکه‌خانه قجری)، کتابخانه (کاخ احمدرضا پهلوی)، موزه خط و کتابت میرعماد (کاخ فرحناز و علی رضا)، موزه ظروف سلطنتی (کاخ اشرف پهلوی) و موزه مردم‌شناسی (کاخ شمس پهلوی).";
            }
            if (tab.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "12.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "تبریز در قرن ششم هجری اقامتگاه و پناهگاه شاعران، ادیبان و عرفای بسیاری بوده است. این مشاهیر به دلیل مشکلات و جنگ‌ها از سرزمین‌های خود دور شده و برای تأمین امنیت خود در تبریز ساکن می‌شدند. بعد از مرگ، تدریجاً آن‌ها را در گورستانی دفن کردند که به مقبره‌الشعرا یا گورستان سرخاب معروف شد. بنا بر کتاب‌های تاریخی حدود ۴۰۰ تن از مشاهیر ایران و دیگر سرزمین‌ها در این گورستان دفن شده‌اند. نخستین دفن شده در این گورستان که در کتب تاریخی نام او ثبت شده باشد، اسدی طوسی است. اسدی طوسی شاعر و ادیب قرن پنجم، دارنده اولین لغت‌نامه زبان فارسی و کهن‌ترین دست‌نویس به جا مانده به زبان فارسی است. آخرین تن هم شهریار، محمد حسین بهجت تبریزی شاعر معروف ِحیدر بابا است. از دیگر افراد صاحب‌نام دفن شده در مقبره الشعرا تبریز می‌توان به خاقانی، میرزا طاهر خوشنویس و ظهیرالدین فاریابی اشاره کرد. متأسفانه این گورستان نیز از گزند زلزله سال ۱۱۵۸ در امان نماند و بعد از زلزله متروکه شد. تا اینکه در سال ۱۳۵۰ به‌منظور مرمت و بازسازی، مسابقه‌ی طراحی بنای یادبود، برای شعرای مدفون در این گورستان برگزار شد. ";
            }
            if (ghaz.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "7.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "در گوشه ای از شهر قزوین کلیسایی سرخ رنگ خودنمایی می کند که سال هاست دیگر کسی در آن به عبادت نمی پردازد و غبار فراموشی بر تنش نشسته است. نامش کانتور است اما آن را با نام برج ناقوس نیز می شناسند و چون توسط روس ها ساخته شده است با عنوان کلیسای روسی (Russian Church) نیز از آن یاد می کنند. زمانی پیروان مذهب ارتدکس مسیحیت در آن به راز و نیاز و برگزاری مراسم شان می پرداختند؛ اما حالا دیگر اثری از آنها دیده نمی شود و حتا صدایی از ناقوس کلیسا نیز به گوش نمی رسد. امروزه این کلیسا به یک بازارچه کوچک صنایع دستی تبدیل شده است.معرفی آثار باستانی و بنای تاریخی قزوین";
            }
        }

        private void pictureBox3_MouseClick(object sender, MouseEventArgs e)
        {
            if (esf.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "3.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = " عمارت عالی قاپو در قرن یازدهم هجری در شش طبقه احداث شده است. هر طبقه تزئینات هنری خاصی را دارا می باشد . از قسمتهای مهم این کاخ ، ایوان طبقه سوم ، حوض مسی در ا“ و تالار پذیرائی همین طبقه که با زیباترین نوع نقاشی و گچ بری تزئین شده است . تالار موسیقی طبقه ششم و تزئینات گچبری بی نظیر آن و اغلب کارهای هنری به وسیله رضا عباسی هنرمند مشهور آن دوران انجام شده است .";
            }
            if (teh.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "19.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "مجموعه کاخ نیاوران یکی از جاهای تاریخی تهران است که در ابتدا متعلق به فتحعلی شاه قاجار بود. فضای ابتدایی آن نیزاری بود که به دستور شاه کاخی کوچک در کنار آن بنا شد. اما در زمان پهلوی، به دستور محمدرضا شاه این کاخ تخریب و کاخی بزرگتر به جای آن ساخته شد. این کاخ به عنوان اقامتگاه تابستانی خاندان سلطنتی مورد استفاده قرار می‌گرفت. کاخ موزه نیاوران با ۱۱ هکتار مساحت، توسط بزرگترین هنرمندان آن زمان آیینه‌کاری، گچ‌بری و کاشی‌کاری شد.";
            }
            if (tab.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "13.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "در محوطه‌ی ایستگاه آتش‌نشانی تبریز، برجی آجری به ارتفاع ۲۳ دیده می‌شود که قدمتش به اواخر دوره‌ی قاجار می‌رسد. تا مدت‌ها برای دیده‌بانی آتش‌سوزی و اعلام آتش از این برج استفاده می‌شد به همین دلیل به این برج یانقین می‌گویند. در زبان ترکی یانقین به معنای آتش و آتش‌سوزی است. برج آتش نشانی تبریز دارای محوطه داخلی دایره‌ای شکل و پله‌های مارپیچ تا بالای برج است و اولین نمونه‌ی آتش‌نشانی و برج اعلام خطر آتش در ایران محسوب می‌شود. نگهبانی همیشه در بالای این برج از ۸ دریچه‌ی آن تمام شهر را زیر نظر داشته و هنگام رخ دادن آتش، زنگ را به صدا درمی‌آورده تا آتش‌نشانان به محل حادثه بروند. کاربری جانبی برج هم سیستم راهنمایی و مسیریابی بوده و عملکردی شبیه به فانوس‌های دریایی داشته است. مردم شهر و مسافران از طریق چراغی که در بالای برج همیشه روشن بوده راه خود را پیدا می‌کردند.";
            }
            if (ghaz.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "8.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                pictureBox7.Visible = false;
                label1.Visible = false;
                label7.Text = "این عمارت کلاه‌فرنگی که نام آن کاخ پرطرفدار چهل‌ستون اصفهان را در ذهن تداعی می‌کند، در حقیقت نسخه متفاوتی از بنایی است که در اصفهان به دست صفویان احداث گردیده است. وجود بناهایی به نام‌های عالی‌قاپو و چهل‌ستون در قزوین عجیب نیست، چراکه قزوین مدت‌ها و پیش از آنکه اصفهان به پایتخت صفویان منتقل گردد، مقر فرماندهی و پایتخت صفویان بوده است. کاخ‌موزه چهل‌ستون قزوین که تنها بنای کلاه‌فرنگی برجای‌مانده از مجموعه کاخ‌های سلطنتی شاه تهماسب یکم (دومین پادشاه سلسله صفویان) محسوب می‌شود، نه‌تنها به دلیل معماری ناب و قدمت تاریخی بسیار بالایی که دارد، شهرت فراوانی را برای خود دست‌وپا کرده است، بلکه به دلیل محافظت از مجموعه آثار گران‌بها و نفیسی از زیباترین شاهکارهای برجای‌مانده از برترین اساتید خوشنویسی کشورمان به موزه‌ای ارزشمند برای شیفتگان هنر و معماری ایران مبدل گشته است.";
            }

        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
             if (esf.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "1.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                pictureBox7.Visible = false;
                label1.Visible = false;
                label7.Text = "در قسمت شرق رودخانه زاینده رود و پل خواجو از آثار دوره صفویه در سال ۱۰۶۰ هجری ، مصادف با زندگی شاه عباس دوم احداث شده است . پل خواجو در طراحی قدیم برای چندین منظور در نظر گرفته شده است . قسمت فوقانی برای حرکت سریع و عبور کالسکه ها، و چهارپایان بوده در حالی که بخش تحتانی عمدتاً برای حرکت آرام و توقف و تأمل عابرین پیاده بوده است . قسمت زیرین تماماً از سنگ و ملات ساروج ساخته ، شده و دهانه های عبور آب به صورت بند با تخته های قطور چوبی قابل کنترل بوده و با ، بستن کامل دهانه ها سطح آب در قسمت غربی پل بالا آمده و دریاچه کوچکی را به وجود می آورد . در سمت شرقی ، پلکانهای سنگی انسان را تا حد تماس با آب به پائین هدایت می کند . ضمن اینکه این پلکانها خود محلی برای، نشستن و لذت بردن از مناظر طبیعی می باشد  . ";
            }
            if (teh.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "17.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "موزه آبگینه و سفال یکی از جالب‌ترین جاهای دیدنی تهران است که در خیابان سی تیر واقع شده است. این بنا که در ابتدا متعلق به قوام‌السلطنه، یکی از سیاستمداران حکومت قاجار بوده است، اکنون تبدیل به موزه سفال و آبگینه شده. گردشگران در این موزه می‌توانند انواع اجسام و ظروف سفالی و شیشه‌ای که از سایت‌های باستانی و طی حفاری‌های مختلف به دست آمده را مشاهده کنند. همچنین فضای موزه که محل زندگی یکی از افراد نزدیک به حکومت قاجار بوده نیز در نوع خود بسیار دیدنی و جالب خواهد بود.";
            }
            if (tab.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "11.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "در اواخر دوره صفویه برج آجری منشوری شکل با قاعده‌ی ۱۶ ضلعی در ۳ طبقه احداث شد. این برج آجری در دوران قاجار محل دادن انعام و خلعت از طرف حکومت و دربار به حکام و شاهزادگان آذربایجان بوده است. از همین رو به آن برج خلعت پوشان تبریز می‌گویند. آخرین مراسم سلطنتی در این برج، به سال ۱۲۹۱ هجری شمسی و حکومت صمد خان مراغه‌ای بازمی‌گردد. بعدازآن دیگر هیچ مراسمی در این برج برگزار نشد.این روزها برج خلعت پوشان در ۱۰ کیلومتری جاده تبریز ـ تهران، در جنوب محله کرکج و در جوار رودخانه میدان چایی واقع شده است و محوطه آن در اختیار دانشکده کشاورزی دانشگاه تبریز قرار دارد.";
            }
            if (ghaz.Checked == true)
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox6.Visible = false;
                pictureBox5.Visible = true;
                pictureBox5.ImageLocation = "5.jpg";
                button1.Visible = true;
                label7.Visible = true;
                label6.Visible = false;
                label5.Visible = false;
                label4.Visible = false;
                label3.Visible = false;
                label2.Visible = false;
                label1.Visible = false;
                pictureBox7.Visible = false;
                label7.Text = "بقعه متبرک شاهزاده حسین، فرزند امام رضا (ع)، یکی از زیارتگاه‌های مهم شهر قزوین است که گفته می‌شود حضرت علی بن موسی الرضا (ع) در جریان سفر به خراسان در منزل «داوود بن عیسی غازی» اقامت می‌کند و فرزند دو ساله‌اش که در جریان این سفر همراهش بود، به‌علت بیماری فوت می‌کند و در همین محل به خاک سپرده می‌شود.قدیمی‌ترین و زیباترین اثر در امامزاده شاهزاده حسین (ع)، در چوبی منبت‌کاری است که قدمت آن به سال ۹۶۷ هجری قمری می‌رسد. از دیگر بخش‌های جذاب امامزاده می‌توان به کتیبه‌هایی اشاره کرد که مزین به آیات «هل اتی علی الانسان حين من الدهر» و سوره مبارکه جمعه هستند و با رنگ‌های طلایی، لاجوردی و خط نسخ کار شده‌اند.";
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
