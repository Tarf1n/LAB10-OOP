using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_10
{
    public interface IInit
    {
        void Init();
        void RandomInit();
    }

    public interface ICloneable<T>
    {
        T Clone();
        T ShallowCopy();
    }
}
