using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp2026
{
    internal class FunstionPointeres
    {
        //デリゲート
        delegate void delHoge(int num);

        delegate int delSample(int num);

        delegate float delpointAverage(int[] num);

        private static void Main(string[] args)
        {
            /*
            delHoge delHogeInst = new delHoge(Hoge1);

            delHogeInst += new delHoge(Hoge2);

            delHogeInst(20);

            delSample delSampleInst = new delSample(Sample);

            Console.WriteLine(delSampleInst(20));

            Action<int> actionHogeInst = Hoge1;

            actionHogeInst += Hoge2;

            actionHogeInst(20);

            Func<int,int> funcSampleInts = Sample;

            Console.WriteLine("これはFuncの関数の返り値です : {0}", funcSampleInts(20));

            Func<int, int ,string> funcSample2Ints = Sample2;

            Console.WriteLine("これはFunc2の関数の返り値です : {0}", funcSample2Ints(20,200));

            */

            //問題１
            Console.WriteLine("問題１");

            //アクションにメソッドを生成させる
            Action<int> actionCallTeacher = CallSekiTeacher;

            //ランダムを生成する
            Random random = new Random();

            //１～３までの数値をランダムに入れる
            int randomNumber = random.Next(1, 4);

            //何回呼んだかをメソッドに送る(数字は思いつかなかったのでランダムにしました)
            actionCallTeacher(randomNumber);

            Console.WriteLine();

            //問題２
            Console.WriteLine("問題２");

            //ファンクにメソッドを生成させる
            //delpointAverage delpointAverageInst = new delpointAverage(CalcAverage);
            Func<int[], float> funcPointAverageInst = CalcAverage;

            //点数の配列
            int[] pointArray = new int[6] { 5, 10, 20, 35, 55, 80 };

            //点数の平均を表示する
            //Console.WriteLine("点数の平均は{0}でした", delpointAverageInst(pointArray));
            Console.WriteLine("点数の平均は{0}でした", funcPointAverageInst(pointArray));

            Console.WriteLine();

            //問題３
            Console.WriteLine("問題３");

            //アクションに二つのメソッドを生成させる
            Action<int> actionNumber = CalcDouble;
                        actionNumber += CalcSquared;

            //１１という数をメソッドに送る
            actionNumber(11);
        } 

        private static void Hoge1(int num)
        {
            Console.WriteLine("これはHoge1メソッドで引数は{0}です",num);
        }

        private static void Hoge2(int num)
        {
            Console.WriteLine("これはHoge2メソッドで引数+10は{0}です", num + 10);
        }

        private static int Sample(int num)
        {
            return num + 5;
        }

        private static string Sample2(int num1 , int num2)
        {
            return (num1 + num2).ToString();
        }

        /// <summary>
        /// 関先生を呼ぶメソッド
        /// </summary>
        /// <param name="num">返事をするまでに呼んだ回数</param>
        private static void CallSekiTeacher(int num)
        {
            Console.WriteLine("関先生は{0}回呼んだら返事をしてくれました", num);
        }

        /// <summary>
        /// 配列の平均を求めるメソッド
        /// </summary>
        /// <param name="pointArray">点数の配列</param>
        /// <returns>配列の平均値</returns>
        private static float CalcAverage(int[] pointArray)
        {
            //合計値
            float sum = 0;

            //点数の合計を求める
            foreach(int point in pointArray)
            {
                sum += point;
            }

            //点数の平均を求める
            return sum / pointArray.Length;
        }

        /// <summary>
        /// 数値を二倍にするメソッド
        /// </summary>
        /// <param name="num">二倍にする数</param>
        private static void CalcDouble(int num)
        {
            Console.WriteLine("二倍にした数は{0}です", num * 2);
        }

        /// <summary>
        /// 数値を二乗にするメソッド
        /// </summary>
        /// <param name="num">二乗にする数</param>
        private static void CalcSquared(int num)
        {
            Console.WriteLine("二乗した数は{0}です", num * num);
        }
    }
}
