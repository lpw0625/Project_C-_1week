namespace Project_1_GameFlow
{
    internal class Program
    {
        static public void Method()
        {
            int playerHp = 150;
            string playerName = "세이버";
            Console.WriteLine(playerName);
            Console.WriteLine(playerHp);

            // * 참조 0개를 나온다면 지금 실행한 코드에 해당 영역은 아무데도 안쓰고 있다는것.
        }
        public static void SetTextColor(string text, string color)
        {
            // 원래 콘솔의 글자색을 저장하여 함수 종료 후 원래대로 복구
            ConsoleColor originalColor = Console.ForegroundColor;

            try
            {
                // string을 ConsoleColor 열거형으로 변환
                if (Enum.TryParse(color, true, out ConsoleColor newColor))
                {
                    // 변환에 성공하면 색상 변경
                    Console.ForegroundColor = newColor;
                }
                else
                {
                    // 변환 실패 시 경고 메시지 출력
                    Console.WriteLine($"[경고] '{color}' 색상은 유효하지 않습니다. 원래 색상으로 출력합니다.");
                }

                // 색상이 변경된 상태로 문자열 출력
                Console.WriteLine(text);
            }
            finally
            {
                // try 블록의 내용이 실행된 후, 무조건 원래 색상으로 되돌리기
                Console.ForegroundColor = originalColor;


            }

        }


        static void Main(string[] args)
        {

            #region 프로그래밍 언어의 기본 문법 - 메소드(함수)

            // 기본 형태

            // 접근지정자 리턴타입 함수이름 (타입 변수이름)
            // public void 함수이름 (int num) 

            // C#에서의 특징
            // 1. 메소드는 클래스 안에서 정의되어야 한다.
            // 2. 메소드의 선언과 사용 방식이 다르다.
            // 2-1 선언은 구현되지 않은 내용을 직접 정의하는 것. 범위로 표현을 해준다.
            // 함수 선언 이흐 중괄호로 내용을 표시
            // 2-2 정의된 함수를 사용하기 위해서는 함수의 이름과 소괄호를 함께 호출한다.

            // 함수를 만들어줘. 접근 지정자를 public으로 만들어줘. 반환 타입을 void로 함수 이름을 xxx로 해줘. 매개 인자를 누락.

            // 콘솔 환경, 언어는 C#, 특정 문자열의 색상을 다른 색상으로 변경해주는 함수를 만들어줘.
            // 접근 지정자는 public, 반환 값은 너가 정해줘, 함수 이름은 SetTextColor로, 메개 변수를 색상의 이름으로 받을 수 있도록 타입을 string으로 변수 이름을 color로 만들어줘

            #endregion

            #region 프로그래밍 언어의 기본 문법


            #endregion


            #region 게임 개발 영역
            // 주석 : 컴퓨터가 읽지 못하는 영역. 
            // 내용을 정리, 코드를 구독하는 다른 사람을 위해 작성하는 영역.
            // Tip : ctrl + k + c : 범위 주석 활성화
            // ctrl + K + u 범위 주석 비활성화
            // shift + alt + 방향키 위 아래 
            // ctrl + k + s 선택된 영역 코드를 묶기
            // ctrl + k + d 코드 열을 자동으로 맞추기.

            // 1. 타이틀
            #region 타이틀
            {
                // 타이틀 화면 표시
                TitleArea();

                // 메인 로직 시작
                Console.WriteLine("\n\n게임이 시작되었습니다!");
                // 여기에 게임의 메인 로직을 추가하세요.

                Console.ReadKey();
            }

            /// <summary>
            /// 게임 타이틀과 시작 버튼 영역을 콘솔에 표시합니다.
            /// </summary>
            static void TitleArea()
            {
                Console.Clear();
                Console.Title = "전사의 모험";

                // 배경색과 글자색 설정
                Console.BackgroundColor = ConsoleColor.Black;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Clear();

                // 중앙 정렬을 위한 여백 계산
                int centerCol = Console.WindowWidth / 2;
                int centerRow = Console.WindowHeight / 2;

                // 게임 로고 (ASCII 아트)
                string[] gameLogo = new string[]
                {
            @"   _______   __           ______       ",
            @"  / ____/ | / /___ ______/ ____/__  ___ ",
            @" / / __/  |/ / __ `/ ___/ / __/ _ \/ _ \",
            @"/ /_/ / /|  / /_/ / /  / / / /  __/  __/",
            @"\____/_/ |_/\__,_/_/  /_/ /_/\___/\___/ "
                };

                // 로고 출력
                int logoStartY = centerRow - gameLogo.Length / 2 - 3;
                int logoStartX = centerCol - gameLogo[0].Length / 2;

                for (int i = 0; i < gameLogo.Length; i++)
                {
                    Console.SetCursorPosition(logoStartX, logoStartY + i);
                    Console.WriteLine(gameLogo[i]);
                }

                // 시작 버튼
                string startButton = "   [ 시작 ]   ";
                string startButtonUnderline = "===============";
                int buttonStartY = logoStartY + gameLogo.Length + 5;
                int buttonStartX = centerCol - startButton.Length / 2;


                Console.SetCursorPosition(buttonStartX, buttonStartY);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(startButton);

                // 깜빡이는 효과를 위한 반복문
                while (!Console.KeyAvailable)
                {
                    Console.SetCursorPosition(buttonStartX, buttonStartY);
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine(startButton);

                    Thread.Sleep(500); // 0.5초 대기

                    Console.SetCursorPosition(buttonStartX, buttonStartY);
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine(startButton);
                    Console.WriteLine(startButtonUnderline);

                    Thread.Sleep(500); // 0.5초 대기
                }

                Console.ResetColor();
                Console.Clear();

                // 사용자가 키를 누르면 깜빡임 중단
                Console.ReadKey(true);
                #endregion

                // "C# 으로 작성을 할거야. 콘솔 환경에서 타이틀을 만들어줘. 
                // 콘솔 창의 타이틀을 설정 
                // 타이틀은 게임 화면에 이미지와 게임 시작 버튼으로 이루어 져있는 영역.

                // 2. 캐릭터
                // 캐릭터는 체력, 공격력, 방어력 존재 => 데이터 영역
                // UI => 유저 영역;
                // 게임 캐릭터의 체력과 공격력을 설정한 후 콘솔 환경에서 UI로 화면에 떠오르게 만들어줘.

                #region 캐릭터
                {
                    string playerName = "세이버";
                    float playerHp = 150.0f;
                    int playerMaxHealth = 200;
                    int playerATK = 35;

                    DisplayCharacterUI(playerName, playerHp, playerMaxHealth, playerATK);

                    Console.WriteLine("\n\n아무 키나 눌러서 종료...");
                    Console.ReadKey();
                }

                /// <summary>
                /// 캐릭터의 체력과 공격력 UI를 콘솔에 표시합니다.
                /// </summary>
                static void DisplayCharacterUI(string name, float hp, int maxHealth, int atk)
                {
                    Console.Clear();
                    Console.Title = "게임 스탯";
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.White;

                    string border = "======================================";

                    Console.WriteLine(border);
                    Console.WriteLine($"[ {name} ]");
                    Console.WriteLine(border);

                    Console.Write("체력: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    PrintHealthBar(hp, maxHealth);
                    Console.WriteLine($" ({hp}/{maxHealth})");

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"공격력: {atk}");

                    Console.ResetColor();
                    Console.WriteLine(border);
                }

                /// <summary>
                /// 현재 체력과 최대 체력을 기반으로 체력 바를 그립니다.
                /// </summary>
                static void PrintHealthBar(float currentHealth, int maxHealth)
                {
                    Console.OutputEncoding = System.Text.Encoding.UTF8;

                    float barSize = 20.0f;
                    float healthRatio = currentHealth / maxHealth;
                    int filledBars = (int)(healthRatio * barSize);

                    // 원래 색상을 저장
                    ConsoleColor originalColor = Console.ForegroundColor;

                    Console.Write("[");

                    // 채워진 부분은 빨간색으로 출력
                    Console.ForegroundColor = ConsoleColor.Red;
                    for (int i = 0; i < filledBars; i++)
                    {
                        Console.Write("\u2588"); // 유니코드 문자로 빨간색 블록 출력
                    }

                    // 빈 부분은 원래 색상으로 되돌려 출력
                    Console.ForegroundColor = originalColor;
                    for (int i = filledBars; i < barSize; i++)
                    {
                        Console.Write("-");
                    }
                    Console.Write("]");

                    // 함수 종료 전 원래 색상으로 다시 한 번 되돌리기
                    Console.ForegroundColor = originalColor;
                }
            }

            /// <summary>
            /// 현재 체력과 최대 체력을 기반으로 체력 바를 그립니다.
            /// </summary>
            /// <param name="currentHealth">현재 체력</param>
            /// <param name="maxHealth">최대 체력</param>
            static void PrintHealthBar(int currentHealth, int maxHealth)
            {
                int barSize = 20; // 체력 바의 크기
                float healthRatio = (float)currentHealth / maxHealth;
                int filledBars = (int)(healthRatio * barSize);

                Console.Write("[");

                // 채워진 부분
                for (int i = 0; i < filledBars; i++)
                {
                    Console.Write("#");
                }
                // 빈 부분
                for (int i = filledBars; i < barSize; i++)
                {
                    Console.Write("-");
                }
                Console.Write("]");
            }
        }
        #endregion

        // 3. 전투

        // 4. 보상

        // 5. 성장

        // 6. 스토리 
        #endregion


        #region 변수의 선언
        // 변수의 선언 및 초기화


        // 변수  : 특정 타입의 데이터를 메모리에 저장해서 다시 사용하기 위한 데이터.
        // 정수, 실수(부동소수점), 문자,
        // 타입 뒤에 변수를 구분하기 위한 이름을 지어준다.


        // 내가 정수를 사용하고 싶다면? int
        // 내가 실수를 사용하고 싶다면? float
        // 내가 문자열을 사용하고 싶다? string
        // 내가 문자를 사용하고 싶다? char

        // 정수의 이름 : playerHP
        // 실수의 이름 : playTime (시간을 초단위로 표현)
        // 문자열의 이름 : content
        // 문자의 이름 : myChar 

        //int num1 = 10;
        //    float numfloat1 = 1.1f;
        //    string myString = "안녕!";
        //    char myChar = 'A';

        //    int playerHP = 100;
        //    float playTime = 30.5f;
        //    string title = "전사의 모험";
        //    char myChar2 = 'A'; 
        #endregion





        // (과제)

        // AI 가 만들어준 데이터를 다은 데이터로 바꾸어 보세요
        // Ai 질문을 할 때 변수의 이름과 타입을 지정해서 질문을 하세요
        // Ex) 플레이어 체력과 공격력을 playerHP, playerATK로 지어줘
    }


}

