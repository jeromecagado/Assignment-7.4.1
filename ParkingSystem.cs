using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7._4._1
{
    internal class ParkingSystem
    {
        public int big;
        public int medium;
        public int small;
        public Dictionary<int, int> parkingMap = new();

        public ParkingSystem(int big, int medium, int small)
        {
            parkingMap[1] = big;
            parkingMap[2] = medium;
            parkingMap[3] = small;
        }

        public bool AddCar(int carType)
        {
            if (parkingMap.ContainsKey(carType))
            {
                int value = parkingMap[carType];
                if (value > 0)
                {
                    parkingMap[carType]--;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }
    }
}
