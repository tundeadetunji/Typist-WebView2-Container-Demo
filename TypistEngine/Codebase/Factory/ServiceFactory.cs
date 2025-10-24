using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TypistEngine.Codebase.Contract;
using TypistEngine.Codebase.Service;

namespace TypistEngine.Codebase.Repository {
    public class ServiceFactory {

        public static readonly ServiceFactory Instance = new ServiceFactory();

        public RoundFormService createUiService(IRoundFormHost host, int cornerRadius = 20, Color? borderColor = null){
            return new RoundFormService(host, cornerRadius, borderColor);
        }

    }
}
