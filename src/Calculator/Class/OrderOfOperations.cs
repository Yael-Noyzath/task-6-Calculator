using System;
using Calculator.Operations;
using System.Collections.Generic;

namespace Calculator.Operations
{
    public class OrderOfOperations
    {
        public double Evaluator(List<string> dataList)
        {
            Operation op;
            double a = 0, b = 0, res = 0;
            bool isNumber,isNumberB;
            for(int i=0;i<dataList.Count;i++)
            {
                isNumber = double.TryParse(dataList[i], out double number1);
             

                if(!isNumber)
                {
                    //בדיקה שאין 2 אופרטורים רצופים
                    isNumberB=double.TryParse(dataList[i+1], out double number2);
                    if(dataList[i].ToString()=="*" && isNumberB)
                    {
                        a=int.Parse(dataList[i-1]);
                        b=int.Parse(dataList[i+1]);
                        op = new Multiplication();
                        res = op.Compute(a,b);
                        dataList[i-1] = res.ToString();
                        dataList.RemoveAt(i);
                        dataList.RemoveAt(i);
                        i--;
                    }
                    else if(dataList[i].ToString()=="/" && isNumberB)
                    {
                        a=int.Parse(dataList[i-1]);
                        b=int.Parse(dataList[i+1]);
                        op = new Division();
                        res = op.Compute(a,b);
                        dataList[i-1] = res.ToString();
                        dataList.RemoveAt(i);
                        dataList.RemoveAt(i);
                        i--;
                    }
                    else if(!isNumberB)
                    {
                        throw new Exception();
                    }
                    
                }
              
            }
            
            for(int i=0;i<dataList.Count;i++)
            {
                isNumber = double.TryParse(dataList[i], out double number);

                if(!isNumber)
                {
                    //בדיקה שאין 2 אופרטורים רצופים
                    isNumberB=double.TryParse(dataList[i+1], out double number3);
                    if(dataList[i].ToString()=="+" && isNumberB)
                    {
                        a=int.Parse(dataList[i-1]);
                        b=int.Parse(dataList[i+1]);
                        op = new Addition();
                        res = op.Compute(a,b);
                        dataList[i-1] = res.ToString();
                        dataList.RemoveAt(i);
                        dataList.RemoveAt(i);
                        i--;
                    }
                    else if(dataList[i].ToString()=="-" && isNumberB)
                    {
                        if(i==0)
                        {
                            a-=int.Parse(dataList[i+1]);
                            dataList[i+1] = a.ToString();
                            dataList.RemoveAt(i);
                        }
                        else
                        {
                            a=int.Parse(dataList[i-1]);
                            b=int.Parse(dataList[i+1]);
                            op = new Subtraction();
                            res = op.Compute(a,b);
                            dataList[i-1] = res.ToString();
                            dataList.RemoveAt(i);
                            dataList.RemoveAt(i);
                            i--;
                        }
                    
                    }
                    else if(!isNumberB)
                    {
                        throw new Exception();
                    }
                }
            }
            return double.Parse(dataList[0]);
        }
    }
}