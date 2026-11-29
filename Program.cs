using System;
using System.Threading;

namespace UmaTraining
{
    class Trainer
    {
        static void Main(string[] args)
        {

            Random RANDOM = new Random();
            int SPEED = 0;
            int STAMINA = 0;
            int POWER = 0;
            int GUTS = 0;
            int WIT = 0;
            int ENERGY = 100;

            Console.WriteLine("=== UmaTraining ===");
            Console.WriteLine();

            Console.WriteLine("Welcome to UmaTraining! Let's start - First, what's the name of your HORSE?");
            string NAME = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(NAME))
            {
                NAME = "Ichigo Hurry";
            }
            else if (NAME == "Haru Urara")
            {
                SPEED = SPEED + 8;
                STAMINA = STAMINA + 6;
                POWER = POWER + 9;
                GUTS = GUTS + 9;
                WIT = WIT + 8;

                Console.WriteLine();
                Console.WriteLine($"{NAME} hum?");
            }

            Console.WriteLine();
            Console.WriteLine($"That's a good name! Let's do our BEST for {NAME}!");

            Console.WriteLine("Loading (WAIT A MINUTE)...");

            Console.WriteLine();
            Console.WriteLine("Fun fact: Did you know this program has made in C#?");
            Thread.Sleep(7555);

            Console.WriteLine();
            Console.WriteLine("Before start, do you want some TIPS (Perfect for beginners - Y/N; Y is Default)?");
            string CHOICE = Console.ReadLine()?.Trim().ToUpper();

            if (CHOICE == "N")
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("Alright, Let's begin!");
            }
            else
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("=== TIPS ===");

                Console.WriteLine();
                Console.WriteLine($"You're a Trainer, your goal is train {NAME} and win the RACE!");
                Console.WriteLine("You have 11 turns to prepare your HORSE to race");

                Console.WriteLine();
                Console.WriteLine($"{NAME} have status: SPEED, STAMINA, POWER, GUTS, WIT and ENERGY.");
                Console.WriteLine("Every single STATUS has your singularity to WIN THE RACE:");

                Console.WriteLine();
                Console.WriteLine("SPEED: The max velocity your HORSE can reach (Wins a little of POWER too).");
                Console.WriteLine("STAMINA: Determines the breath of your HORSE in the RACE (Wins a little of GUTS too).");
                Console.WriteLine("POWER: The powerful status to reach and up your SPEED rapidly more (Wins a little of STAMINA too).");
                Console.WriteLine("GUTS: The determination to confronts the opponents (Wins a little of POWER and Speed too).");
                Console.WriteLine("WIT: Horse's strategy in the track (Wins a little of SPEED and ENERGY).");
                Console.WriteLine("ENERGY: When you train your HORSE, your ENERGY has going passed away. In low ENERGY, you can FAIL with your trains.");

                Console.WriteLine();
                Console.WriteLine("After this, enter anything to CONTINUE");
                string CONTINUE = Console.ReadLine();

                if (CONTINUE == "Kochi Debut")
                {
                    Console.WriteLine();
                    Console.WriteLine("Do you know so much, hum? You're a Haru fan?");
                    Thread.Sleep(3333);

                    SPEED = SPEED + 9;
                    STAMINA = STAMINA + 7;
                    POWER = POWER + 10;
                    GUTS = GUTS + 10;
                    WIT = WIT + 9;
                }
            }

            int TURNS = 11;

            while (TURNS > 0)
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine($"=== Make DEBUT! Turns: {TURNS}/11 ===");
                Console.WriteLine($"Energy: {ENERGY}");
                Console.WriteLine($"SPD: {SPEED}/100. STA: {STAMINA}/100. PWR: {POWER}/100. GTS: {GUTS}/100. WIT: {WIT}/100.");

                Console.WriteLine();
                Console.WriteLine("What do you do now?");

                Thread.Sleep(2000);

                Console.WriteLine();
                Console.WriteLine("1. Train SPEED");
                Console.WriteLine("2. Train STAMINA");
                Console.WriteLine("3. Train POWER");
                Console.WriteLine("4. Train GUTS");
                Console.WriteLine("5. Train WIT");
                Console.WriteLine("6. Recovery ENERGY");

                string OPTION = Console.ReadLine();

                switch (OPTION)
                {
                    //Speed Option
                    case "1":

                    if (ENERGY <= 0)
                        {
                            Console.Clear();
                            int SPEEDM = RANDOM.Next(1, 11);
                            Console.WriteLine($"Your HORSE has failed in training with no ENERGY! Speed lost: {SPEEDM}");
                            SPEED = SPEED - SPEEDM;

                            if (SPEED < 0)
                            {
                                SPEED = 0;
                            }
                        }
                    else if (ENERGY <= 45)
                        {
                            int LUCKYSPD = RANDOM.Next(1, 3);
                            if (LUCKYSPD == 1)
                            {
                                Console.Clear();
                                int SPEEDU = RANDOM.Next(7, 14);
                                int POWERU = RANDOM.Next(1, 8);
                                int ENERGYM = RANDOM.Next(15, 26);
                                Console.WriteLine($"Your HORSE ran much! Speed gain: {SPEEDU}.");

                                SPEED = SPEED + SPEEDU;
                                POWER = POWER + POWERU;
                                ENERGY = ENERGY - ENERGYM;

                                if (ENERGY < 0)
                                {
                                    ENERGY = 0;
                                }
                            }
                            else
                            {
                                Console.Clear();
                                int SPEEDM = RANDOM.Next(1, 11);

                                Console.WriteLine($"Your HORSE has failed in training with low ENERGY! Speed lost: {SPEEDM}");
                                SPEED = SPEED - SPEEDM;

                                if (SPEED < 0)
                                {
                                    SPEED = 0;
                                }
                            }
                        }
                    else if (ENERGY >= 46)
                        {
                            Console.Clear();
                            int SPEEDU = RANDOM.Next(7, 14);
                            int POWERU = RANDOM.Next(1, 8);
                            int ENERGYM = RANDOM.Next(15, 26);
                            Console.WriteLine($"Your HORSE ran much! Speed gain: {SPEEDU}.");

                            SPEED = SPEED + SPEEDU;
                            POWER = POWER + POWERU;
                            ENERGY = ENERGY - ENERGYM;

                            if (ENERGY < 0)
                            {
                                ENERGY = 0;
                            }
                        }

                    TURNS--;
                    Thread.Sleep(2000);   
                    break;

                    //Stamina Option
                    case "2":

                    if (ENERGY <= 0)
                        {
                            Console.Clear();
                            int STAMINAM = RANDOM.Next(1, 11);
                            Console.WriteLine($"Your HORSE has failed in training with no ENERGY! Stamina lost: {STAMINAM}");
                            STAMINA = STAMINA - STAMINAM;

                            if (STAMINA < 0)
                            {
                                STAMINA = 0;
                            }
                        }
                    else if (ENERGY <= 45)
                        {
                            int LUCKYSTA = RANDOM.Next(1, 3);
                            if (LUCKYSTA == 1)
                            {
                                Console.Clear();
                                int STAMINAU = RANDOM.Next(7, 14);
                                int GUTSU = RANDOM.Next(1, 8);
                                int ENERGYM = RANDOM.Next(15, 26);
                                Console.WriteLine($"Your HORSE improved its breathing! Stamina gain: {STAMINAU}.");

                                STAMINA = STAMINA + STAMINAU;
                                GUTS = GUTS + GUTSU;
                                ENERGY = ENERGY - ENERGYM;

                                if (ENERGY < 0)
                                {
                                    ENERGY = 0;
                                }
                            }
                            else
                            {
                                Console.Clear();
                                int STAMINAM = RANDOM.Next(1, 11);

                                Console.WriteLine($"Your HORSE has failed in training with low ENERGY! Stamina lost: {STAMINAM}");
                                STAMINA = STAMINA - STAMINAM;

                                if (STAMINA < 0)
                                {
                                    STAMINA = 0;
                                }
                            }
                        }
                    else if (ENERGY >= 46)
                        {
                            Console.Clear();
                            int STAMINAU = RANDOM.Next(7, 14);
                            int GUTSU = RANDOM.Next(1, 8);
                            int ENERGYM = RANDOM.Next(15, 26);
                            Console.WriteLine($"Your HORSE improved its breathing! Stamina gain: {STAMINAU}.");

                            STAMINA = STAMINA + STAMINAU;
                            GUTS = GUTS + GUTSU;
                            ENERGY = ENERGY - ENERGYM;

                            if (ENERGY < 0)
                            {
                                ENERGY = 0;
                            }
                        }

                    TURNS--;
                    Thread.Sleep(2000);   
                    break;

                    //Power Option
                    case "3":

                    if (ENERGY <= 0)
                        {
                            Console.Clear();
                            int POWERM = RANDOM.Next(1, 11);
                            Console.WriteLine($"Your HORSE has failed in training with no ENERGY! Power lost: {POWERM}");
                            POWER = POWER - POWERM;

                            if (POWER < 0)
                            {
                                POWER = 0;
                            }
                        }
                    else if (ENERGY <= 45)
                        {
                            int LUCKYPWR = RANDOM.Next(1, 3);
                            if (LUCKYPWR == 1)
                            {
                                Console.Clear();
                                int POWERU = RANDOM.Next(7, 14);
                                int STAMINAU = RANDOM.Next(1, 8);
                                int ENERGYM = RANDOM.Next(15, 26);
                                Console.WriteLine($"Your HORSE was powerful! Power gain: {POWERU}.");

                                POWER = POWER + POWERU;
                                STAMINA = STAMINA + STAMINAU;
                                ENERGY = ENERGY - ENERGYM;

                                if (ENERGY < 0)
                                {
                                    ENERGY = 0;
                                }
                            }
                            else
                            {
                                Console.Clear();
                                int POWERM = RANDOM.Next(1, 11);

                                Console.WriteLine($"Your HORSE has failed in training with low ENERGY! Power lost: {POWERM}");
                                POWER = POWER - POWERM;

                                if (POWER < 0)
                                {
                                    POWER = 0;
                                }
                            }
                        }
                    else if (ENERGY >= 46)
                        {
                            Console.Clear();
                            int POWERU = RANDOM.Next(7, 14);
                            int STAMINAU = RANDOM.Next(1, 8);
                            int ENERGYM = RANDOM.Next(15, 26);
                            Console.WriteLine($"Your HORSE was powerful! Power gain: {POWERU}.");

                            POWER = POWER + POWERU;
                            STAMINA = STAMINA + STAMINAU;
                            ENERGY = ENERGY - ENERGYM;

                            if (ENERGY < 0)
                            {
                                ENERGY = 0;
                            }
                        }

                    TURNS--;
                    Thread.Sleep(2000);   
                    break;

                    //Guts Option
                    case "4":

                    if (ENERGY <= 0)
                        {
                            Console.Clear();
                            int GUTSM = RANDOM.Next(1, 11);
                            Console.WriteLine($"Your HORSE has failed in training with no ENERGY! Guts lost: {GUTSM}");
                            GUTS = GUTS - GUTSM;
                            if (GUTS < 0)
                            {
                                GUTS = 0;
                            }
                        }
                    else if (ENERGY <= 45)
                        {
                            int LUCKYGTS = RANDOM.Next(1, 3);
                            if (LUCKYGTS == 1)
                            {
                                Console.Clear();
                                int GUTSU = RANDOM.Next(7, 14);
                                int SPEEDU = RANDOM.Next(1, 8);
                                int STAMINAU = RANDOM.Next(1, 8);
                                int ENERGYM = RANDOM.Next(15, 26);
                                Console.WriteLine($"Your HORSE was determined and dangerous! Guts gain: {GUTSU}.");

                                GUTS = GUTS + GUTSU;
                                SPEED = SPEED + SPEEDU;
                                STAMINA = STAMINA + STAMINAU;
                                ENERGY = ENERGY - ENERGYM;

                                if (ENERGY < 0)
                                {
                                    ENERGY = 0;
                                }
                            }
                            else
                            {
                                Console.Clear();
                                int GUTSM = RANDOM.Next(1, 11);

                                Console.WriteLine($"Your HORSE has failed in training with low ENERGY! Guts lost: {GUTSM}");
                                GUTS = GUTS - GUTSM;

                                if (GUTS < 0)
                                {
                                    GUTS = 0;
                                }
                            }
                        }
                    else if (ENERGY >= 46)
                        {
                            Console.Clear();
                            int GUTSU = RANDOM.Next(7, 14);
                            int SPEEDU = RANDOM.Next(1, 8);
                            int STAMINAU = RANDOM.Next(1, 8);
                            int ENERGYM = RANDOM.Next(15, 26);
                            Console.WriteLine($"Your HORSE was determined and dangerous! Guts gain: {GUTSU}.");

                            GUTS = GUTS + GUTSU;
                            SPEED = SPEED + SPEEDU;
                            STAMINA = STAMINA + STAMINAU;
                            ENERGY = ENERGY - ENERGYM;

                            if (ENERGY < 0)
                            {
                                ENERGY = 0;
                            }
                        }

                    TURNS--;
                    Thread.Sleep(2000);   
                    break;

                    //Wit Option
                    case "5":

                    if (ENERGY <= 0)
                        {
                            Console.Clear();
                            Console.WriteLine($"Your HORSE has failed in training with no ENERGY!");
                        }
                    else if (ENERGY <= 45)
                        {
                            int LUCKYWIT = RANDOM.Next(1, 3);
                            if (LUCKYWIT == 1)
                            {
                                Console.Clear();
                                int WITU = RANDOM.Next(7, 14);
                                int SPEEDU = RANDOM.Next(1, 8);
                                int LUCKYENY = RANDOM.Next(5, 11);
                                Console.WriteLine($"Your HORSE become more experienced! Wit gain: {WITU}.");

                                WIT = WIT + WITU;
                                SPEED = SPEED + SPEEDU;
                                ENERGY = ENERGY + LUCKYENY;

                                if (ENERGY > 100)
                                {
                                    ENERGY = 100;
                                }
                            }
                            else
                            {
                                Console.Clear();
                                Console.WriteLine($"Your HORSE has failed in training with low ENERGY!");
                            }
                        }
                    else if (ENERGY >= 46)
                        {
                            Console.Clear();
                            int WITU = RANDOM.Next(7, 14);
                            int SPEEDU = RANDOM.Next(1, 8);
                            int LUCKYENY = RANDOM.Next(5, 11);
                            Console.WriteLine($"Your HORSE become more experienced! Wit gain: {WITU}.");

                            WIT = WIT + WITU;
                            SPEED = SPEED + SPEEDU;
                            ENERGY = ENERGY + LUCKYENY;

                            if (ENERGY > 100)
                            {
                                ENERGY = 100;
                            }
                        }

                    TURNS--;
                    Thread.Sleep(2000);   
                    break;

                    //Recovery option
                    case "6":

                    int LUCKYENY = RANDOM.Next(30, 71);
                    if (LUCKYENY <= 40)
                        {
                            Console.Clear();
                            Console.WriteLine($"Your HORSE was aflited - Sleep Deprived. Recovery: {LUCKYENY}");
                            ENERGY = ENERGY + LUCKYENY;

                            if (ENERGY > 100)
                            {
                                ENERGY = 100;
                            }
                        }
                    else if (LUCKYENY <= 60)
                        {
                            Console.Clear();
                            Console.WriteLine($"Your HORSE sleep well! - Well-Rested. Recovery: {LUCKYENY}");
                            ENERGY = ENERGY + LUCKYENY;

                            if (ENERGY > 100)
                            {
                                ENERGY = 100;
                            }
                        }
                    else if (LUCKYENY >= 61)
                        {
                            Console.Clear();
                            Console.WriteLine($"Your HORSE full recovery! - All-Well. Recovery: {LUCKYENY}");
                            ENERGY = ENERGY + LUCKYENY;

                            if (ENERGY > 100)
                            {
                                ENERGY = 100;
                            }
                        }
                    
                    TURNS--;
                    Thread.Sleep(2000);
                    break;

                    default:

                    Console.Clear();
                    Console.WriteLine("Sorry, this option doesn't exist. Try again");
                    Thread.Sleep(2000);
                    break;
                }
            }

            Console.Clear();
            Console.WriteLine("It's DEBUT DAY! Are you ready? Press anything to CONTINUE");
            Console.WriteLine($"Energy: {ENERGY}");
            Console.WriteLine($"SPD: {SPEED}/100. STA: {STAMINA}/100. PWR: {POWER}/100. GTS: {GUTS}/100. WIT: {WIT}/100.");

            int MIXUP = SPEED + STAMINA + POWER + GUTS + WIT;
            int STATUSOVER = MIXUP / 10;
            string CONTINUE2 = Console.ReadLine();

            Console.Clear();
            Console.WriteLine("=== Debut's Race ===");
            Console.WriteLine("Narrator: Ok, the race is about to START! Get ready for the show!");
            Thread.Sleep(3000);

            Console.Clear();
            Console.WriteLine("3");
            Thread.Sleep(1000);
            Console.WriteLine("2");
            Thread.Sleep(1000);
            Console.WriteLine("1...");
            Thread.Sleep(1000);
            Console.WriteLine("GO, GO, GO!");
            Thread.Sleep(2000);
            Console.Clear();

            if (STATUSOVER >= 40)
            {
                Console.WriteLine($"And there's {NAME}! {NAME} is not going stop until finish the race!");
                Thread.Sleep(2000);
                Console.WriteLine($"Oh god! {NAME} is rushing like crazy!");
                Thread.Sleep(2000);
                Console.WriteLine("The FINAL STRAIGHT! The decision is now!");
                Thread.Sleep(2000);
                Console.WriteLine("Just 200m! It's now!");
                Thread.Sleep(2000);
                Console.Clear();

                int FINALDECISION = RANDOM.Next(1, 4);

                if (FINALDECISION == 1 && NAME == "Haru Urara")
                {
                    Console.WriteLine("...");
                    Thread.Sleep(2000);
                    Console.WriteLine($"THE IMPOSSIBLE HAS BECOME TRUE! THE AUDIENCE GOES CRAZY!");
                    Thread.Sleep(2000);
                    Console.WriteLine("A single and a little horse, from Kochi district, in Dirt and Sprint races make the IMPOSSIBLE!");
                    Thread.Sleep(2000);
                    Console.WriteLine($"{NAME}, IS THE WINNER IN ARIMA KINEN!");
                }
                else if (FINALDECISION == 2 && NAME == "Haru Urara")
                {
                    Console.WriteLine("...");
                    Thread.Sleep(2000);
                    Console.WriteLine($"{NAME} are close but enough! {NAME} guaranteed the 2nd place in ARIMA KINEN!");
                    Thread.Sleep(2000);
                    Console.WriteLine("Your determination has been your fuel to stay in this place!");
                    Thread.Sleep(2000);
                    Console.WriteLine("She cound't win this race today, but she wins the HEART of all Japan!");
                }
                else if (FINALDECISION == 3 && NAME == "Haru Urara")
                {
                    Console.WriteLine("...");
                    Thread.Sleep(2000);
                    Console.WriteLine($"{NAME} make a great race from the IMPOSSIBLE! {NAME} guaranteed the 3rd place in ARIMA KINEN!");
                    Thread.Sleep(2000);
                    Console.WriteLine("A moment of applauds and much scream!");
                    Thread.Sleep(2000);
                    Console.WriteLine("The Japan sees a new and the most superation HISTORY!");
                }

                else if (FINALDECISION == 1)
                {
                    Console.WriteLine("...");
                    Thread.Sleep(2000);
                    Console.WriteLine($"{NAME} is the WINNER! {NAME} is the WINNER FROM ARIMA KINEN!");
                    Thread.Sleep(2000);
                    Console.WriteLine("A new horse enter to TURF HISTORY!");
                }
                else if (FINALDECISION == 2)
                {
                    Console.WriteLine("...");
                    Thread.Sleep(2000);
                    Console.WriteLine($"{NAME} are close but enough! {NAME} guaranteed the 2nd place in ARIMA KINEN!");
                    Thread.Sleep(2000);
                    Console.WriteLine("A great achievement for a little horse but with a BIG HEART!");
                }
                else if (FINALDECISION == 3)
                {
                    Console.WriteLine("...");
                    Thread.Sleep(2000);
                    Console.WriteLine($"{NAME} made a great race but not this year! {NAME} guaranteed the 3rd place in ARIMA KINEN!");
                    Thread.Sleep(2000);
                    Console.WriteLine("A horse make the best for all their fans, and the audience applauds!");
                }
            }
            else
            {
                int POSITION = RANDOM.Next(4, 11);
                
                Console.WriteLine($"{NAME} ran hard, but it wasn't enough this time...");
                Thread.Sleep(2000);
                Console.WriteLine($"{NAME} finished in {POSITION}th place. Made a good race in this legend RACE!");
            }

            Thread.Sleep(4000);
            Console.Clear();
            Thread.Sleep(2000);
            Console.WriteLine("The End.");
            Thread.Sleep(2000);

            Console.WriteLine();
            Console.WriteLine($"{NAME} Status:");
            Thread.Sleep(2000);
            Console.WriteLine($"SPD: {SPEED}/100.");
            Thread.Sleep(1000);
            Console.WriteLine($"STA: {STAMINA}/100.");
            Thread.Sleep(1000);
            Console.WriteLine($"PWR: {POWER}/100.");
            Thread.Sleep(1000);
            Console.WriteLine($"GTS: {GUTS}/100.");
            Thread.Sleep(1000);
            Console.WriteLine($"WIT: {WIT}/100.");
            Thread.Sleep(5000);

            Console.WriteLine($"Rating: {STATUSOVER}");
            Thread.Sleep(2000);
            Console.Clear();

            Console.WriteLine("Game creator: Lyn Myrk");
            Thread.Sleep(2500);
            Console.WriteLine("Thanks for playing my game!");
            Thread.Sleep(3000);
            Console.Clear();
            Thread.Sleep(3000);
        }
    }
}