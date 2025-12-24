// Код из Приложения А (govnokod.ru)
// Используется ТОЛЬКО для демонстрации рефакторинга

using System;
using System.Collections.Generic;
using System.Windows.Forms;

class example
{
    // ===== Фрагмент 1 =====
    private void set_mode(bool mod)
    {
        if (mod == true)
        {
            label1.Enabled = true;  
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = false;
            button4.Enabled = false;
        }
        else
        {
            label1.Enabled = false;
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = true;
            button4.Enabled = true;
        }
    }

    Label label1 = new Label();
    Button button1 = new Button();
    Button button2 = new Button();
    Button button3 = new Button();
    Button button4 = new Button();

    // ===== Фрагмент 2 =====
    public int GetValue()
    {
        int a = 5;
        return a;
    }

    // ===== Фрагмент 3 =====
    public int Sum(int a, int b)
    {
        int result = 0;
        result = a + b;
        return result;
    }

    // ===== Фрагмент 4 =====
    public void PrintText(string text)
    {
        if (text != null)
        {
            Console.WriteLine(text);
        }
    }

    // ===== Фрагмент 5 =====
    public void CheckString(string s)
    {
        if (s == "")
        {
            Console.WriteLine("Empty");
        }
        else
        {
            Console.WriteLine(s);
        }
    }

    // ===== Фрагмент 6 =====
    public void PrintList(List<string> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Console.WriteLine(list[i]);
        }
    }

    // ===== Фрагмент 7 =====
    public void Toggle(bool flag)
    {
        if (flag == true)
        {
            flag = false;
        }
        else
        {
            flag = true;
        }
    }

    // ===== Фрагмент 8 =====
    public int Multiply(int x, int y)
    {
        int res = 1;
        res = x * y;
        return res;
    }

    // ===== Фрагмент 9 =====
    public void CheckAge(int age)
    {
        if (age >= 18)
        {
            Console.WriteLine("Adult");
        }
        if (age < 18)
        {
            Console.WriteLine("Child");
        }
    }

    // ===== Фрагмент 10 =====
    public void PrintContacts(List<string> contacts)
    {
        bool first = true;
        string txtContacts = "";

        foreach (string contact in contacts)
        {
            if (first != true)
                txtContacts += ";";
            first = false;

            txtContacts += contact;
        }

        Console.WriteLine(txtContacts);
    }

    // ===== Фрагмент 11 =====
    public void ShowMessage(bool ok)
    {
        if (ok == true)
        {
            Console.WriteLine("OK");
        }
    }

    // ===== Фрагмент 12 =====
    public int GetNumber()
    {
        int x = 10;
        return x;
    }

    // ===== Фрагмент 13 =====
    public void Process(int a)
    {
        if (a > 0)
        {
            Console.WriteLine("Positive");
        }
        else
        {
            Console.WriteLine("Negative");
        }
    }

    // ===== Фрагмент 14 =====
    public int Square(int x)
    {
        int result;
        result = x * x;
        return result;
    }

    // ===== Фрагмент 15 =====
    public void PrintIfTrue(bool flag)
    {
        if (flag == true)
        {
            Console.WriteLine("True");
        }
    }

    // ===== Фрагмент 16 =====
    public void PrintNumbers()
    {
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine(i);
        }
    }

    // ===== Фрагмент 17 =====
    public bool IsPositive(int x)
    {
        if (x > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // ===== Фрагмент 18 =====
    public void PrintName(string name)
    {
        if (name != null)
        {
            Console.WriteLine(name);
        }
    }

    // ===== Фрагмент 19 =====
    public int Increment(int x)
    {
        x = x + 1;
        return x;
    }

    // ===== Фрагмент 20 =====
    public void ShowStatus(int status)
    {
        if (status == 1)
        {
            Console.WriteLine("Active");
        }
        else
        {
            Console.WriteLine("Inactive");
        }
    }

    // ===== Фрагмент 21 =====
    public void ToggleCloud()
    {
        if (Game1.clou == true)
        {
            Game1.clou = false;
        }
        else
        {
            Game1.clou = true;
        }
    }
}

static class Game1
{
    public static bool clou = false;
}
