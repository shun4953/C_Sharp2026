using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp2026
{
    internal class Shark : FishBase
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="minSize">最小サイズ</param>
        /// <param name="maxSize">最大サイズ</param>
        /// <param name="eatHabits">食性</param>
        /// <param name="isMammal">哺乳類か？</param>
        /// <param name="tailFin">尾びれの向き</param>
        public Shark
              (float minSize,
               float maxSize,
               string eatHabits,
               bool isMammal,
               string tailFin
               ) : base(
               minSize,
               maxSize,
               eatHabits,
               isMammal,
               tailFin
               )
        {

        }

        /// <summary>
        /// サメについての説明メソッド
        /// </summary>
        public void SharkIntroduction()
        {
            //魚の最小サイズと最大サイズを表示する
            Console.WriteLine("体長:{0}m～{1}m", minSize, maxSize);

            //魚の食性を表示する
            Console.WriteLine("食性:{0}", eatHabits);

            //もしその魚が哺乳類なら
            if (isMammal == true)
            {
                //哺乳類だと表示する
                Console.WriteLine("哺乳類です");
            }
            //哺乳類ではないなら
            else
            {
                //哺乳類ではないと表示する
                Console.WriteLine("哺乳類ではありません");
            }

            //魚の尾びれの向きについて表示する
            Console.WriteLine("尾びれの向きは{0}です", tailFin);
        }

        /// <summary>
        /// サメの生息域の配列メソッド
        /// </summary>
        /// <returns>サメの生息域</returns>
        public override string[] HabitatArea()
        {
            return new string[] { "太平洋", "大西洋", "インド洋", "紅海" };
        }
    }

}
