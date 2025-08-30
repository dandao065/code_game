using System.Threading.Channels;

internal class Ex_03
{
    static void Main()
    {
        guessing_game();
        dice_game();
    }
    static void guessing_game()
    //Game đoán số
    {
        int money = 100; //vốn ban đầu
        int winCount = 0;//đếm số lần thắng
        int loseCount = 0;//đếm số lần thua
        Console.WriteLine("Welcome to [Guess the number]");
        Console.WriteLine("Level:\n\tHard: 4 times\n\tAverage: 7 times\n\tEasy: 10 times");
        Console.WriteLine("Reward/Lose coins for each round:\n\tHard: 4$\n\tAverage: 7$\n\tEasy: 10$");
        do
        {
            Console.WriteLine("You choose level: ... [1-Hard; 2-Average; 3-Easy]");
            int level = Convert.ToInt32(Console.ReadLine());
            int play_times = level == 1 ? 4 : (level == 2 ? 7 : 10); //tenary operator: đk?giá trị khi đúng: giá trị khi sai
            int reward = level == 1 ? 4 : (level == 2 ? 7 : 10);

            //computer choose a number from 1-100
            Random rnd = new Random();//thuật toán chọn số ngẫu nhiên
            int comp_num = rnd.Next(0, 100) + 1;//[1,100]

            //biến lưu trữ win or lose
            bool is_won = false;
            //ask user to guess
            for (int i = 0; i < play_times; i++)
            {
                Console.Write($"{i + 1}. Your number [1-100]: ");
                int man_num = Convert.ToInt32(Console.ReadLine());
                //check the number
                if (man_num == comp_num)
                {
                    is_won = true;
                    Console.WriteLine("You're genius!");
                    break;//thoát khỏi vòng lặp
                }
                else if (man_num > comp_num)
                {
                    //hint if the number is bigger or smaller
                    Console.WriteLine("Your number is bigger than mine");
                }
                else
                {
                    Console.WriteLine("Your number is smaller than mine");
                }
            }
            if (!is_won)
            {
                Console.WriteLine($"The number is {comp_num}");
            }
            if (!is_won)
            {
                money -= reward;
                loseCount++;
                Console.WriteLine($"You lose {reward}$\nTotal money: {money}$.");
            }
            else
            {
                money += reward;
                winCount++;
                Console.WriteLine($"You win {reward}$\nTotal money: {money}$.");
            }
            if (money <= 0)
            {
                Console.WriteLine("Out of money. Game over!");
                break;
            }
            //ask if user wanna play again.
            else
            {
                Console.WriteLine("Wanna play again? <y/n>");
                string ans = Console.ReadLine();
                if (ans.ToLower().Equals("n"))
                {
                    Console.WriteLine("Bye, see u again!");
                    break;//thoát vòng lặp do...while
                }
            }
        }
        while (true);
    }
    static void dice_game()
    //trò chơi tài xỉu, 2 xúc sắc.
    {
        int money = 100;
        int winCount = 0;
        int loseCount = 0;
        int reward = 5;
        Console.WriteLine("Chao mung den voi game [Tai Xiu]");
        Console.WriteLine("If you win/lose, recieve/lose 5$, if guess 5 and correct/wrong, recieve/lose 15$/5$.");
        do
        {             
            //computer throw the dices from 1-6
            Random rnd = new Random();//thuật toán lấy số ngẫu nhiên
            int dice_1 = rnd.Next(1, 7);
            int dice_2 = rnd.Next(1, 7);
            int dice = dice_1 + dice_2;
            string result;
            if (dice>5)
            {
                result = "t";
            }
            else if (dice<5)
            {
                result = "x";
            }
            else
            {
                result = "5";
            }

            //biến lưu trữ thắng thua
            bool is_won = false;

            //yêu cầu người dùng đoán tài/xỉu/5
            Console.Write("Ban doan tai/xiu/5 <t/x/5>: ");
            string guess = Console.ReadLine();

            //so sánh với kết quả máy
            if (guess==result& guess=="t"|| guess == result & guess == "x")
            {
                money += reward;
                winCount++;
                Console.WriteLine($"Ban da thang them {reward}$, tong tien: {money}$");
            }
            else if (guess == result & guess == "5")
            {
                money += 3 * reward;
                winCount++;
                Console.WriteLine($"Ban da thang them {3*reward}$, tong tien: {money}$");
            }
            else
            {
                money-= reward;
                loseCount++;
                Console.WriteLine($"Ban da thua {reward}$, tong tien: {money}");
            }
            if (money <= 0)
            {
                Console.WriteLine("Ban da het tien. Tro choi ket thuc.");
                break;
            }
            else
            {
                //hỏi người chơi có chơi tiếp ko
                Console.WriteLine("Ban co choi tiep ko: co/khong <c/k>");
                string ans = Console.ReadLine();
                if (ans.ToLower().Equals('k'))
                {
                    Console.WriteLine("Bye! Hen gap lai");
                    break;//thoát vòng lặp do...while
                }
            }
        }
        while (true);
    }
}