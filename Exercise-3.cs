using System;
using System.Globalization;
class Program
{
    static void Main()
    {
        
    }


    static void Ex_01()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int tien = 100;

        Console.WriteLine("Chào mừng bạn đến với trò chơi đoán số!");
        Console.WriteLine("----------------------------------------");
        do
        {

            Console.WriteLine($"Bạn có {tien}$");
            if (tien <= 0)
            {
                Console.WriteLine("Bạn đã hết tiền, trò chơi kết thúc!");
                break;
            }
            if (tien < 30)
            {
                Console.WriteLine($"Bạn chỉ còn {tien}$ không đủ để chơi, trò chơi kết thúc!");
                break;
            }

            Console.WriteLine("Chọn 1 level: \n\t- Khó: 4 lần đoán (10$)\n\t- Trung bình: 7 lần đoán (7$)\n\t- Dễ: 10 lần đoán (4$)");
            Console.WriteLine("Nhập level: \n1-Khó \n2-Trung bình \n3-Dễ");
            string inputlevel = Console.ReadLine();
            int level = 0;
            

            //kiem tra level hop le
            if ((inputlevel == "1" || inputlevel == "2" || inputlevel == "3") && (int.TryParse(inputlevel, out level)))
            {
                int giacuoc = level == 1 ? 10 : (level == 2 ? 7 : 4);

                if (tien < giacuoc)
                {
                    Console.WriteLine("Bạn không đủ tiền để chơi level này, vui lòng chọn level khác!");
                    Console.WriteLine("----------------------------");
                    Console.ReadKey();
                    continue;
                }
                switch (level)
                {
                    case 1:
                    {
                        level = 1;
                        Console.WriteLine("Bạn chọn level khó");
                        break;
                    }
                    case 2:
                    {
                        level = 2;
                        Console.WriteLine("Bạn chọn level trung bình");
                        break;
                    }
                    case 3:
                    {
                        level = 3;
                        Console.WriteLine("Bạn chọn level dễ");
                        break;
                    }
                }

                
                
                int solanchoi = level == 1 ? 4 : (level == 2 ? 7 : 10); //so lan choi
                int cuoc = level == 1 ? 10 : (level == 2 ? 7 : 4); //thuong cuoc
                int cuocthua = cuoc;

                Random rnd = new Random();
                int socandoan = rnd.Next(1, 101);

                bool isWin = false;

                for (int i = 1;i <= solanchoi; i++)
                {
                    Console.WriteLine($"Lần {i}, bạn đoán số mấy (1-100):");
                    string inputsodoan = Console.ReadLine();
                    if (int.TryParse(inputsodoan, out int sodoan))
                    {
                        if (sodoan == socandoan)
                        {
                            isWin = true;
                            Console.WriteLine("Bạn đoán đúng rồi");
                            break;
                        }
                        else
                        {
                            if (sodoan < socandoan)
                            {
                                Console.WriteLine("Số bạn đoán nhỏ hơn kết quả");
                            }
                            else
                            {
                                Console.WriteLine("Số bạn đoán lớn hơn kết quả");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Vui lòng nhập số hợp lệ!");
                        i--; //khong tinh lan doan nay
                        continue;
                    }
                }
                if (isWin)
                {
                    tien = tien + cuoc;
                    Console.WriteLine($"Bạn đã thắng. Số cần đoán là {socandoan}, bạn còn {tien}$");
                }
                else
                {
                    tien = tien - cuocthua;
                    Console.WriteLine($"Bạn đã thua. Số cần đoán là {socandoan}, bạn còn {tien}$");
                }
                Console.Clear();
                Console.WriteLine("Bạn có muốn chơi tiếp không? (y/n):");
                string choilai = Console.ReadLine();
                if (choilai.ToLower() != "y")
                {
                    
                    break;
                }
            }
            else
            {
                Console.WriteLine("Vui lòng chọn level hợp lệ!");
                Console.WriteLine("----------------------------");
                Console.ReadKey();
                continue;
            }
        } while (true);      
    }

    static void Ex_02()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Chao mung ban den voi tro choi tai xiu!");
        Console.WriteLine("----------------------------------------");

        int tien = 100;
        int solanthang = 0;
        int solanthua = 0;
        float tilethang = (solanthang / (solanthang + solanthua)) * 100;

        do
        {
            Random rnd = new Random();
            int xucxac1 = rnd.Next(1, 7);
            int xucxac2 = rnd.Next(1,7);
            int tongxucxac = xucxac1 + xucxac2;

            Console.WriteLine($"Bạn có {tien}$ để chơi");
            if (tien <5)
            {
                Console.WriteLine("Bạn không đủ tiền để chơi, trò chơi kết thúc!");
                break;
            }

            Console.WriteLine("Bạn chọn tài hay xỉu? (t/x/5):");
            Console.WriteLine("t-tài (tổng số nút (6-12) \nx-xỉu (tổng số nút 1-4) \n 5 = x3");
            string inputChoice = Console.ReadLine();

            if (inputChoice.ToLower() != "t" && inputChoice.ToLower() != "x" && inputChoice != "5")
            {
                Console.WriteLine("Vui lòng chọn t,x hoặc 5!");
                Console.WriteLine("----------------------------");
                Console.ReadKey();
                continue;
            }

            switch (inputChoice.ToLower())
            {
                case "t":
                {
                    Console.WriteLine("Bạn chọn tài");
                    break;
                }
                case "x":
                {
                    Console.WriteLine("Bạn chọn xỉu");
                    break;
                }
                case "5":
                {
                    Console.WriteLine("Ban chọn 5");
                    break;
                }

            }

            if (((inputChoice.ToLower() == "x") && (tongxucxac <= 4)) || ((inputChoice.ToLower() == "t") && (tongxucxac >5 )))
            {
                bool isWin = true;
                tien = tien + 5;
                solanthang++;
                Console.WriteLine($"Kết quả là {xucxac1} và {xucxac2}, tổng là {tongxucxac}");
                Console.WriteLine("Bạn đã đoánn trúng");
            }
            else if ((inputChoice.ToLower() == "5") && (tongxucxac == 5))
            {
                bool isWin = true;
                tien = tien + 15;
                solanthang++;
                Console.WriteLine($"Kết quả là {xucxac1} và {xucxac2}, tổng là {tongxucxac}");
                Console.WriteLine($"Bạn thật may mắn");
            }
            else
            {
                bool isWin = false;
                solanthua++;
                Console.WriteLine($"Kết quả là {xucxac1} và {xucxac2}, tổng là {tongxucxac}");
                Console.WriteLine("Bạn đã đoán sai");
                tien = tien - 5;
            }

            Console.WriteLine($"Bạn có muốn chơi tiếp không ? (y/n):");
            string choilai = Console.ReadLine();
            if (choilai.ToLower() != "y")
            {
                break;
            }

        } while (true);
        Console.WriteLine($"Số lần thắng của bạn là: {solanthang}");
        Console.WriteLine($"Số lần thua của bạn là: {solanthua}");
        Console.WriteLine($"Tỉ lệ thắng: {tilethang}%");

        


    }
}


