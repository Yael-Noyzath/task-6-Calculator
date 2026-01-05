using System;

namespace Calculator.Operations{

    public class Parser{

        public List<string> dataList(string input)
        {
            List<string> data = new List<string>();
            string currentNumber = "";
            foreach(char c in input)
            {
                switch(c)
                {
                    case '+':
                    case '-':
                    case '*':
                    case '/':
                        if(currentNumber != "")
                        {
                            data.Add(currentNumber);  // מוסיפים את המספר שנאסף
                            currentNumber = "";
                        }
                        data.Add(c.ToString());     // מוסיפים את האופרטור
                        break;
                    default:
                        // תו מספרי
                        currentNumber += c;
                        break;
                }
            }
            if(currentNumber != "")
                data.Add(currentNumber);

            return data;
        }
    }
}