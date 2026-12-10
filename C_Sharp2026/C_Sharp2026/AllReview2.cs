using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp2026
{
    /*

    internal class AllReview2
    {
        private static void Main(string[] args)
        {
            //問題１
            Console.WriteLine("問題１");

            //１～５までの数値が入った配列
            int[] firstArray = new int[5] { 1, 2, 3, 4, 5 };

            //配列内のすべての数値を表示するまで繰り返す
            for (int i = 0; i < firstArray.Length; i++)
            {
                //元の数値に５倍したものを表示する
                Console.WriteLine(firstArray[i] * 5);
            }

            Console.WriteLine();

            //問題２
            Console.WriteLine("問題２");

            //１～９までの数値が入った配列
            int[] secondArray = new int[9] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            Console.WriteLine("変更前");

            //配列の順番を表示するメソッドを呼び出す
            ArrayOrderInt(secondArray);

            //配列内の数値を保存する
            int shelter = secondArray[1];

            //配列内の数値を移動させる
            secondArray[1] = secondArray[8];

            //もう一方の数値を保存していた数値に置き換える
            secondArray[8] = shelter;

            Console.WriteLine("変更後");

            //配列の順番を表示するメソッドを呼び出す
            ArrayOrderInt(secondArray);

            Console.WriteLine();

            //問題３
            Console.WriteLine("問題３");

            BulletTrain bulletTrain = new BulletTrain
                                         ("こまち",
                                          320,
                                          "東京駅or仙台駅～秋田駅",
                                          336);

            bulletTrain.BulletTrainSpecs();

            Console.WriteLine();

            //問題４＆５
            Console.WriteLine("問題４＆５");

            Console.WriteLine("[クジラ]");

            //クジラの特徴を継承する
            Whales whales = new Whales
                           (25.0f,
                            33.0f,
                            "肉食性",
                            true,
                            "水平");

            //クジラの生息域を継承する
            string[] habitatArea = whales.HabitatArea();

            //クジラについての説明を呼び出す
            whales.WhalesIntroduction();

            //クジラの生息域についての説明を呼び出す
            ArrayOrderString(habitatArea);

            Console.WriteLine("[サメ]");

            //サメの特徴を継承する
            Shark shark = new Shark
                           (1.0f,
                            3.0f,
                            "肉食性",
                            false,
                            "垂直");

            //サメの生息域を継承する
            habitatArea = shark.HabitatArea();

            //サメについての説明を呼び出す
            shark.SharkIntroduction();

            //サメの生息域についての説明を呼び出す
            ArrayOrderString(habitatArea);

            Console.WriteLine("[イワシ]");

            //イワシの特徴を継承する
            Sardine sardine = new Sardine
                           (15.0f,
                            25.0f,
                            "プランクトン食性",
                            false,
                            "垂直");

            //イワシの生息域を継承する
            habitatArea = sardine.HabitatArea();

            //イワシについての説明を呼び出す
            sardine.SardingIntroduction();

            //イワシの生息域についての説明を呼び出す
            ArrayOrderString(habitatArea);
        }

        /// <summary>
        /// 配列の順番を表示するメソッド
        /// </summary>
        private static void ArrayOrderInt(int[] Array)
        {
            Console.Write("現在の配列の順番：");

            //配列内のすべての数値を表示するまで繰り返す
            for(int i = 0; i < Array.Length; i++)
            {
                //もし最後の順番でなければ
                if (i != Array.Length - 1)
                {
                    //「,」が付いた状態で表示する
                    Console.Write("{0},",Array[i]);
                }
                //最後の順番なら
                else
                {
                    //「,」が付いていない状態で表示する
                    Console.WriteLine("{0}", Array[i]);
                }
            }
        }

        private static void ArrayOrderString(string[] Array)
        {
            Console.Write("生息域：");

            //配列内のすべての数値を表示するまで繰り返す
            for (int i = 0; i < Array.Length; i++)
            {
                //もし最後の順番でなければ
                if (i != Array.Length - 1)
                {
                    //「,」が付いた状態で表示する
                    Console.Write("{0},", Array[i]);
                }
                //最後の順番なら
                else
                {
                    //「,」が付いていない状態で表示する
                    Console.WriteLine("{0}", Array[i]);
                }
            }
        }
    }

    */
}
