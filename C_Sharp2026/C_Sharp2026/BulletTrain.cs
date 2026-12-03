using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp2026
{
    internal class BulletTrain
    {

        //名前
        protected string name = "";

        //最大時速
        protected float maxSpeed = 0.0f;

        //運行区間
        protected string route = "";

        //収容人数
        protected int capasity = 0;

        /// <summary>
        /// コンストラクト
        /// </summary>
        public BulletTrain
              (string name,
               float maxSpeed,
               string route,
               int capasity)
        {
            this.name = name;
            this.maxSpeed = maxSpeed;
            this.route = route;
            this.capasity = capasity;
        }

        public void BulletTrainSpecs()
        {
            Console.WriteLine("この新幹線の名前は{0}です",name);

            Console.WriteLine("この新幹線の最大時速は{0}km/hです",maxSpeed);

            Console.WriteLine("この新幹線が運行する区間は{0}です",route);

            Console.WriteLine("この新幹線の収容人数は{0}人までです",capasity);
        }
    }
}
