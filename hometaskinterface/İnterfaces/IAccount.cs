using System;
using System.Collections.Generic;
using System.Text;

namespace hometaskinterface.İnterfaces
{
    public interface IAccount
    {
        bool PasswordChecker(string password);
        void ShowInfo();
    }
}
