namespace TuringMachineEmulator
{
    /// <summary>
    /// Направление движения головки машины Тьюринга
    /// Соответствует функции управления μ
    /// </summary>
    public enum MoveDirection { Left, Right, Stay }

    /// <summary>
    /// Класс, представляющий одну команду машины Тьюринга
    /// Формат: a_k s_i → a_p D s_j
    /// </summary>
    public class Transition
    {
        public char ReadSymbol { get; set; } // a_k - считываемый символ
        public int CurrentState { get; set; } // s_i - текущее состояние
        public char WriteSymbol { get; set; } // a_p - записываемый символ
        public MoveDirection Direction { get; set; } // D - направление движения
        public int NextState { get; set; } // s_j - следующее состояние

        public Transition(char readSymbol, int currentState, char writeSymbol, MoveDirection direction, int nextState)
        {
            ReadSymbol = readSymbol;
            CurrentState = currentState;
            WriteSymbol = writeSymbol;
            Direction = direction;
            NextState = nextState;
        }
    }

    /// <summary>
    /// Основной класс, реализующий эмулятор машины Тьюринга
    /// Соответствует формальному определению T = (A, S, δ, v, μ)
    /// </summary>
    public class TuringMachine
    {
        private List<char> tape; // Лента машины (список символов)
        private int headPosition; // Позиция головки на ленте
        private int currentState; // Текущее состояние (элемент множества S)
        private readonly List<Transition> transitions; // Программа машины (набор команд)
        private readonly int initialState; // Начальное состояние (s₁)
        private readonly int finalState; // Заключительное состояние (s₀)
        private readonly char blankSymbol; // Символ пустой ячейки (λ)

        /// <summary>
        /// Конструктор машины Тьюринга
        /// </summary>
        /// <param name="initialTape">Начальное содержимое ленты</param>
        /// <param name="initialState">Начальное состояние</param>
        /// <param name="finalState">Заключительное состояние</param>
        /// <param name="blankSymbol">Символ пустой ячейки</param>
        /// <param name="transitions">Список команд (программа)</param>
        public TuringMachine(string initialTape, int initialState, int finalState, char blankSymbol, List<Transition> transitions)
        {
            this.tape = initialTape.ToCharArray().ToList();
            this.initialState = initialState;
            this.finalState = finalState;
            this.blankSymbol = blankSymbol;
            this.transitions = transitions;
            Reset();
        }

        /// <summary>
        /// Сброс машины в начальное состояние
        /// </summary>
        public void Reset()
        {
            currentState = initialState;
            headPosition = 0;
            ExtendTapeIfNeeded();
        }

        /// <summary>
        /// Расширение ленты при необходимости (динамическая лента)
        /// Лента бесконечна в обе стороны, реализована через динамический список
        /// </summary>
        private void ExtendTapeIfNeeded()
        {
            while (headPosition < 0)
            {
                tape.Insert(0, blankSymbol);
                headPosition++;
            }

            while (headPosition >= tape.Count)
            {
                tape.Add(blankSymbol);
            }
        }

        /// <summary>
        /// Выполнение одного шага машины Тьюринга
        /// </summary>
        /// <returns>true, если шаг выполнен; false, если достигнуто заключительное состояние</returns>
        public bool Step()
        {
            if (currentState == finalState)
                return false;

            char currentSymbol = tape[headPosition];

            // Поиск команды для текущей пары (символ, состояние)
            var transition = transitions.FirstOrDefault(t =>
                t.CurrentState == currentState && t.ReadSymbol == currentSymbol);

            if (transition == null)
                return false;

            // Выполнение команды:
            // 1. Запись символа (функция v)
            tape[headPosition] = transition.WriteSymbol;

            // 2. Переход в новое состояние (функция δ)
            currentState = transition.NextState;

            // 3. Перемещение головки (функция μ)
            switch (transition.Direction)
            {
                case MoveDirection.Left: headPosition--; break;
                case MoveDirection.Right: headPosition++; break;
                case MoveDirection.Stay: break;
            }

            ExtendTapeIfNeeded();
            return true;
        }

        /// <summary>
        /// Полное выполнение работы машины Тьюринга
        /// </summary>
        /// <param name="verbose">Флаг вывода протокола работы</param>
        public void Run(bool verbose = true)
        {
            int step = 0;
            if (verbose) PrintState(step);

            while (Step())
            {
                step++;
                if (verbose) PrintState(step);
            }

            if (verbose)
            {
                Console.WriteLine($"\nРабота завершена. Итоговое состояние: {GetTapeString()}");
            }
        }

        /// <summary>
        /// Вывод текущей конфигурации машины
        /// Формат: Шаг N: Состояние = qs, Лента = ... [a] ...
        /// </summary>
        /// <param name="step">Номер текущего шага</param>
        public void PrintState(int step)
        {
            Console.Write($"Шаг {step}: Состояние = q{currentState}, Лента = ");

            for (int i = 0; i < tape.Count; i++)
            {
                if (i == headPosition)
                    Console.Write($"[{tape[i]}]");
                else
                    Console.Write(tape[i]);
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Получение содержимого ленты без пустых символов по краям
        /// </summary>
        /// <returns>Результат работы машины</returns>
        public string GetTapeString()
        {
            return new string(tape.ToArray()).Trim(blankSymbol);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Эмулятор машины Тьюринга");
            Console.WriteLine("Алфавит: {a, b, λ}");
            Console.WriteLine("Состояния: 1 (начальное), 2, 3, 4, 5, 6, 0 (заключительное)\n");

            // Создаем команды для правила из примера
            // если Xn-1 = a, то Xn,
            // если Xn-1 = b, то B^n-1 Xn
            var transitions = new List<Transition>
            {
                // Состояние 1
                new Transition('λ', 1, 'λ', MoveDirection.Left, 2),
                new Transition('a', 1, 'a', MoveDirection.Right, 1),
                new Transition('b', 1, 'b', MoveDirection.Right, 1),
                
                // Состояние 2
                new Transition('a', 2, 'a', MoveDirection.Left, 3),
                new Transition('b', 2, 'b', MoveDirection.Left, 3),
                
                // Состояние 3
                new Transition('a', 3, 'λ', MoveDirection.Left, 4),
                new Transition('b', 3, 'b', MoveDirection.Left, 5),
                
                // Состояние 4
                new Transition('a', 4, 'λ', MoveDirection.Left, 4),
                new Transition('b', 4, 'λ', MoveDirection.Left, 4),
                new Transition('λ', 4, 'λ', MoveDirection.Stay, 0),
                
                // Состояние 5
                new Transition('a', 5, 'b', MoveDirection.Left, 5),
                new Transition('b', 5, 'b', MoveDirection.Left, 5),
                new Transition('λ', 5, 'λ', MoveDirection.Stay, 0)
            };

            // создаем команды для правила варианта 9
            // если n - четное, то "ab",
            // если n - нечетное, то Xn (последний символ)
            var transitions2 = new List<Transition>
            {
                // Состояние 1
                new Transition('a', 1, 'a', MoveDirection.Right, 2),
                new Transition('b', 1, 'b', MoveDirection.Right, 2),
                new Transition('λ', 1, 'b', MoveDirection.Left, 5),

                // Состояние 2
                new Transition('a', 2, 'a', MoveDirection.Right, 1),
                new Transition('b', 2, 'b', MoveDirection.Right, 1),
                new Transition('λ', 2, 'λ', MoveDirection.Left, 3),

                // Состояние 3
                new Transition('a', 3, 'a', MoveDirection.Left, 4),
                new Transition('b', 3, 'b', MoveDirection.Left, 4),

                // Состояние 4
                new Transition('a', 4, 'λ', MoveDirection.Left, 4),
                new Transition('b', 4, 'λ', MoveDirection.Left, 4),
                new Transition('λ', 4, 'λ', MoveDirection.Stay, 0),

                // Состояние 5
                new Transition('a', 5, 'a', MoveDirection.Left, 6),
                new Transition('b', 5, 'a', MoveDirection.Left, 6),

                // Состояние 6
                new Transition('a', 6, 'λ', MoveDirection.Left, 6),
                new Transition('b', 6, 'λ', MoveDirection.Left, 6),
                new Transition('λ', 6, 'λ', MoveDirection.Stay, 0),
            };

            // Тест на первом правиле
            TestMachine(transitions, "abba", "abba");
            Console.WriteLine("\n" + new string('=', 50) + "\n");
            TestMachine(transitions, "bbaaa", "bbaaa");

            Console.WriteLine("\n" + "Тест на втором правиле" + "\n");

            // Тест на втором правиле
            TestMachine(transitions2, "aabba", "aabba");
            Console.WriteLine("\n" + new string('=', 50) + "\n");
            TestMachine(transitions2, "bbaa", "bbaa");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        /// <summary>
        /// Функция тестирования машины Тьюринга на заданном входном слове
        /// </summary>
        /// <param name="transitions">Программа машины</param>
        /// <param name="input">Входное слово</param>
        /// <param name="testName">Название теста</param>
        static void TestMachine(List<Transition> transitions, string input, string testName)
        {
            Console.WriteLine($"Тестирование на слове: {testName}");
            Console.WriteLine($"Входное слово: {input}");

            var machine = new TuringMachine(
                initialTape: input,
                initialState: 1,
                finalState: 0,
                blankSymbol: 'λ',
                transitions: transitions
            );

            machine.Run();
        }
    }
}