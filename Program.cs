using System.Text;
using SFML.Audio;
using SFML.Graphics;
using SFML.System;
using SFML.Window;
using BSTVisualizer.Tree;

class Program
{
    static string currentInput = "";        // Current input from keyboard
    static int traversalMode = 0;           // 0 = PreOrder, 1 = InOrder, 2 = PostOrder
    const int MAX_NODES = 15;              // Maximum nodes allowed in BST

    static void Main()
    {
        BST tree = new BST();              // Create new BST
        var rand = new Random();

        RenderWindow window = new RenderWindow(new VideoMode(1000, 700), "BST Visualizer");
        window.Closed += (s, e) => window.Close();

        // Load font
        Font font;
        try { font = new Font("Fonts/AlanSans-VariableFont_wght.ttf"); }
        catch (Exception ex) { Console.WriteLine("Font load error: " + ex.Message); return; }

        // Load sounds
        Sound keyboardSound = null, mouseSound = null;
        try
        {
            keyboardSound = new Sound(new SoundBuffer("Sounds/keyboard.mp3"));
            mouseSound = new Sound(new SoundBuffer("Sounds/mouse.mp3"));
            keyboardSound.Volume = 50;
            mouseSound.Volume = 80;
        }
        catch (Exception ex) { Console.WriteLine("Sound load error: " + ex.Message); }

        // Input handlers
        window.KeyPressed += (s, e) => OnKeyPressed(e, tree, keyboardSound);
        window.MouseButtonPressed += (s, e) => OnMousePressed(e, tree, rand, mouseSound);

        // Main loop
        while (window.IsOpen)
        {
            window.DispatchEvents();
            window.Clear();

            // Gradient background
            for (int i = 0; i < window.Size.Y; i++)
            {
                float t = (float)i / window.Size.Y;
                byte r = (byte)(30 + 70 * t);
                byte g = (byte)(30 + 100 * t);
                byte b = (byte)(60 + 50 * t);
                window.Draw(new RectangleShape(new Vector2f(window.Size.X, 1))
                {
                    FillColor = new Color(r, g, b),
                    Position = new Vector2f(0, i)
                });
            }

            tree.Draw(window, font); // Draw BST

            // UI bottom-left
            float startX = 10, startY = 550, lineHeight = 28;

            // Current input
            window.Draw(new Text("INPUT (20max): " + currentInput, font, 28)
            { FillColor = Color.Yellow, Position = new Vector2f(startX, startY) });

            // Traversal mode display
            string modeName = traversalMode switch
            {
                0 => "Preorder",
                1 => "Inorder",
                2 => "Postorder",
                _ => "Unknown"
            };
            window.Draw(new Text("Traversal: " + modeName + " (Press T)", font, 25)
            { FillColor = Color.Black, Position = new Vector2f(startX, startY + lineHeight) });

            // Traversal output
            window.Draw(new Text(TreeTraversalToString(tree), font, 26)
            { FillColor = Color.White, Position = new Vector2f(startX, startY + 2 * lineHeight) });

            // Instruction to restart
            window.Draw(new Text("Press R to Restart", font, 30)
            { FillColor = Color.Blue, Position = new Vector2f(startX, startY + 3 * lineHeight) });

            window.Display();
        }
    }

    // Handle keyboard input
    static void OnKeyPressed(KeyEventArgs e, BST tree, Sound? keyboardSound)
    {
        char? c = KeyToChar(e.Code);

        // Backspace → delete last digit
        if (e.Code == Keyboard.Key.Backspace && currentInput.Length > 0)
        {
            currentInput = currentInput[..^1];
            keyboardSound?.Play();
        }
        // Enter → insert node if under MAX_NODES
        else if (e.Code == Keyboard.Key.Return && int.TryParse(currentInput, out int value))
        {
            if (tree.CountNodes() < MAX_NODES) // Stop inserting if max reached
            {
                tree.Insert(value);
            }
            currentInput = "";
            keyboardSound?.Play();
        }
        // T → cycle traversal mode: PreOrder → InOrder → PostOrder → PreOrder
        else if (e.Code == Keyboard.Key.T)
        {
            traversalMode = (traversalMode + 1) % 3;
            keyboardSound?.Play();
        }
        // R → reset tree
        else if (e.Code == Keyboard.Key.R)
        {
            tree.Root = null;
            currentInput = "";
            traversalMode = 0;
            keyboardSound?.Play();
        }
        // Digit input (max 20 characters)
        else if (c != null && currentInput.Length < 20)
        {
            currentInput += c;
            keyboardSound?.Play();
        }
    }

    // Handle mouse click → insert random node if under MAX_NODES
    static void OnMousePressed(MouseButtonEventArgs e, BST tree, Random rand, Sound? mouseSound)
    {
        if (tree.CountNodes() < MAX_NODES)
        {
            tree.Insert(rand.Next(1, 100));
            mouseSound?.Play();
        }
    }

    // Return tree traversal as string
    static string TreeTraversalToString(BST tree)
    {
        if (tree.Root == null) return "Tree is empty";

        StringBuilder sb = new StringBuilder();
        switch (traversalMode)
        {
            case 0: tree.PreOrderTraversal(tree.Root, val => sb.Append(val).Append(" ")); break;
            case 1: tree.InOrderTraversal(tree.Root, val => sb.Append(val).Append(" ")); break;
            case 2: tree.PostOrderTraversal(tree.Root, val => sb.Append(val).Append(" ")); break;
        }
        return sb.ToString().Trim();
    }

    // Convert key to char for number keys
    static char? KeyToChar(Keyboard.Key key) => key switch
    {
        Keyboard.Key.Num0 or Keyboard.Key.Numpad0 => '0',
        Keyboard.Key.Num1 or Keyboard.Key.Numpad1 => '1',
        Keyboard.Key.Num2 or Keyboard.Key.Numpad2 => '2',
        Keyboard.Key.Num3 or Keyboard.Key.Numpad3 => '3',
        Keyboard.Key.Num4 or Keyboard.Key.Numpad4 => '4',
        Keyboard.Key.Num5 or Keyboard.Key.Numpad5 => '5',
        Keyboard.Key.Num6 or Keyboard.Key.Numpad6 => '6',
        Keyboard.Key.Num7 or Keyboard.Key.Numpad7 => '7',
        Keyboard.Key.Num8 or Keyboard.Key.Numpad8 => '8',
        Keyboard.Key.Num9 or Keyboard.Key.Numpad9 => '9',
        _ => null
    };
}
