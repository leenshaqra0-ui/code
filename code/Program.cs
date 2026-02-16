

        string text = "successfully";
        Dictionary<char, int> letterCount = new Dictionary<char, int>();

        foreach (char c in text)
        {
            if (letterCount.ContainsKey(c))
            {
                letterCount[c]++;
            }
            else
            {
                letterCount.Add(c, 1);
            }
        }

        foreach (var item in letterCount)
        {
            Console.WriteLine(item.Key + " : " + item.Value);
        }
   
