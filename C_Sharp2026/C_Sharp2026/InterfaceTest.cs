using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp2026
{
    /// <summary>
    /// インターフェイス
    /// </summary>
    interface IGreet
    {
        //挨拶をするためのメソッドを呼び出す
        public void Greeting();
    }


    internal class InterfaceTest : IGreet
    {
        /// <summary>
        /// 挨拶をするためのメソッド
        /// </summary>
        public void Greeting()
        {
            //こんにちはと表示する
            Console.WriteLine("こんにちは");
        }
    }


}
