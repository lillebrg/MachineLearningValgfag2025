using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NLG
{
    public interface INLGRepository
    {
        string GenerateResponse(SessionState state);
        string GenerateDefault();
    }
}
