using System;
using System.Windows.Forms;

namespace GameApp1
{
    public partial class Form1 : Form
    {
        // Игровые переменные
        double golda = 10; // стартовое колличество золота
        double HP_tower = 100; // хп башня 
        double HP_enemy = 100; // хп злодея 
        int wave = 1; // Номер текущей волны 

        double damage_clik = 10; // Урон от клика
        double archer_damage = 0; // Урон лучников
        int enemy_speed = 4; // Начальная скорость врага

        // Цены улучшений в магазине
        double price_UP = 20;
        double price_archer = 30;
        double price_tower = 25;

        int startX = 1850; // Стартовая координата синего врага справа

        // координаты стрелы для полёта под любым углом
        double arrowX;
        double arrowY;

        public Form1()
        {
            InitializeComponent();

            // Настройка основного таймера 
            timer1.Interval = 100;
            timer1.Tick += timer1_Tick_1;
            timer1.Start();

            // Настройка быстрого таймера для плавного полёта стрелы
            timer2.Interval = 3;
            timer2.Tick += timer2_Tick;

            // Привязка кликов
            enemyBox.Click += Form1_Click;
            towerBox.Click += Form1_Click;
            archerBox2.Click += Form1_Click;

            // вышка лучника и стрела скрыты в начале
            archerBox2.Visible = false;
            arrowBox.Visible = false;

            enemyBox.Left = startX;
            updateLable();
        }

        // обновления текста на экране и ценах кнопок
        private void updateLable()
        {
            label1.Text = $"Золото: {golda}";
            label2.Text = $"Волна: {wave}/5 (Враг: {HP_enemy} HP)";
            label3.Text = $"HP башни: {HP_tower}";

            button1.Text = $"Улучшить клик ({price_UP})";
            button2.Text = $"Купить лучника ({price_archer})";
            button3.Text = $"Починить башню ({price_tower})";
        }

        // проверка смерти врага и перехода на следующую волну
        private void CheckEnemyDeath()
        {
            if (HP_enemy <= 0)
            {
                golda += 20;
                wave += 1;

                // Прячем стрелу при смерти врага
                arrowBox.Visible = false;
                timer2.Stop();

                if (wave > 5)
                {
                    HP_enemy = 0;
                    timer1.Stop();
                    label1.Text = $"Золото: {golda}";
                    label2.Text = "Победа! Все 5 волн пройдены!";
                    MessageBox.Show("Поздравляем! Вы отбили все 5 волн!");
                    return;
                }

                enemy_speed += 11;
                HP_enemy = 100;
                enemyBox.Left = startX;
            }
        }

        // Атака при клике
        private void Form1_Click(object sender, EventArgs e)
        {
            if (wave > 5 || HP_tower <= 0) return;

            HP_enemy -= damage_clik;
            CheckEnemyDeath();

            if (wave <= 5)
            {
                updateLable();
            }
        }

        // Основной таймер игры (раз в секунду)
        private void timer1_Tick_1(object sender, EventArgs e)
        {
            if (wave > 5) return;

            // Если лучник куплен — ставим стрелу в центр нижней части красной вышки и запускаем
            if (archer_damage > 0)
            {
                //arrowX = archerBox.Left + (archerBox.Width / 2) - (arrowBox.Width / 2);
                //arrowY = archerBox.Bottom;

                arrowBox.Left = (int)arrowX;
                arrowBox.Top = (int)arrowY;
                arrowBox.Visible = true;
                arrowBox.BringToFront();
                timer2.Start();
            }

           
            // Движение синего врага влево до правой стены чёрной башни
            if (enemyBox.Left > towerBox.Right)
            {
                enemyBox.Left -= enemy_speed;

                if (enemyBox.Left < towerBox.Right)
                {
                    enemyBox.Left = towerBox.Right;
                }
            }
            else
            {
                HP_tower -= 5; // Враг дошёл до чёрной башни и бьёт её
            }

            // Проверка поражения
            if (HP_tower <= 0)
            {
                HP_tower = 0;
                timer1.Stop();
                timer2.Stop();
                updateLable();
                MessageBox.Show("Игра окончена! Башня разрушена.");
                return;
            }

            updateLable();
        }

        // Быстрый таймер полёта стрелы по диагонали (каждые 25 мс)
        private void timer2_Tick(object sender, EventArgs e)
        {
            if (wave > 5 || HP_tower <= 0)
            {
                timer2.Stop();
                return;
            }

            // Находим центр синего врага
            double targetX = enemyBox.Left + (enemyBox.Width / 2);
            double targetY = enemyBox.Top + (enemyBox.Height / 2);

            // Считаем расстояние до цели по X и по Y
            double diffX = targetX - arrowX;
            double diffY = targetY - arrowY;
            double distance = Math.Sqrt(diffX * diffX + diffY * diffY);

            double arrowSpeed = 25; // Скорость полёта стрелы

            // Если стрела долетела до врага
            if (distance <= arrowSpeed)
            {
                //arrowBox.Visible = false;
                //timer2.Stop();

                HP_enemy -= archer_damage;
                CheckEnemyDeath();

                arrowX = archerBox2.Left + (archerBox2.Width / 3) - (arrowBox.Width / 3);
                arrowY = archerBox2.Bottom;

                if (wave <= 5)
                {
                    updateLable();
                }
                return;
            }
           

            // Сдвигаем стрелу ровно по прямой линии к врагу (под любым углом)
            arrowX += (diffX / distance) * arrowSpeed;
            arrowY += (diffY / distance) * arrowSpeed;

            arrowBox.Left = (int)arrowX;
            arrowBox.Top = (int)arrowY;
            
        }

        // Кнопка 1: Улучшить клик
        private void button1_Click_1(object sender, EventArgs e)
        {
            if (golda >= price_UP)
            {
                golda -= price_UP;
                damage_clik += 5;
                price_UP += 10;
                updateLable();
            }
        }

        // Кнопка 2: Купить / улучшить лучника
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (golda >= price_archer)
            {
                golda -= price_archer;
                archer_damage += 5;
                price_archer += 40;

                // Показываем красную вышку лучника при покупке
                archerBox2.Visible = true;
                archerBox2.BringToFront();

                updateLable();
            }
        }

        // Кнопка 3: Починить башню
        private void button3_Click_1(object sender, EventArgs e)
        {
            if (golda >= price_tower)
            {
                golda -= price_tower;
                HP_tower += 20;
                price_tower += 10;
                updateLable();
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }

        private void button4_Click(object sender, EventArgs e)
        {
            if (golda >= price_archer)
            {
                golda -= price_archer;
                archer_damage += 5;
                price_archer += 15;

                // Показываем красную вышку лучника при покупке
                archerBox2.Visible = true;
                archerBox2.BringToFront();

                updateLable();
            }
        }

       

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
