using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp2026
{
    internal class FishBase
    {
        //問題４

        //最小サイズ
        protected float minSize = 0.0f;

        //最大サイズ
        protected float maxSize = 0.0f;

        //食性
        protected string eatHabits = "";

        //哺乳類か？
        protected bool isMammal = false;

        //問題５

        //尾びれの向き
        protected string tailFin = "";

        public FishBase
              (float minSize,
               float maxSize,
               string eatHabits,
               bool isMammal,
               string tailFin
               )
        {
            this.minSize = minSize;
            this.maxSize = maxSize;
            this.eatHabits = eatHabits;
            this.isMammal = isMammal;
            this.tailFin = tailFin;
        }

        /// <summary>
        /// 魚についての生息域の原型メソッド
        /// </summary>
        /// <returns>魚の生息域</returns>
        public virtual string[] HabitatArea()
        {
            return new string[] { "生息域" };
        }

        public void FichBaseFunction()
        {
            Console.WriteLine("これはFishBaseです。");
        }

        interface FishLength
        {
            void FishLengthFunction();
        }
    }
}
