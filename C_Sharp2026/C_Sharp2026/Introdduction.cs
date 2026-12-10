using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp2026
{
    internal class Introdduction : IIntrodduction
    {
        /// <summary>
        /// 自己紹介用のメソッド
        /// </summary>
        public void Introdductioning()
        {
            //名前
            Console.WriteLine("名前:山本 駿乃丞");

            //性別
            Console.WriteLine("性別:男性");

            //身長
            Console.WriteLine("身長:１６２～１６３cm");

            Console.WriteLine();


            //検定
            Console.WriteLine("取得した検定:情報処理２級、プログラミング検定２級");

            //資格
            Console.WriteLine("取得した資格:なし");

            Console.WriteLine();

            //好きな食べ物
            Console.WriteLine("好きな食べ物:トンカツ");

            //好きなゲーム
            Console.WriteLine("好きなゲーム:マインクラフト、ロブロックス");

            //好きな動物
            Console.WriteLine("好きな動物:ネコ、オオカミ");

            //趣味
            Console.WriteLine("趣味:絵描き、ゲーム");
        }
        
    }

    /// <summary>
    /// インターフェイス
    /// </summary>
    interface IIntrodduction
    {
        //自己紹介をするためのメソッドを呼び出す
        public void Introdductioning();
    }




}
