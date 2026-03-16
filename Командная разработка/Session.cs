using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Командная_разработка;

namespace Командная_разработка
{
    public static class Session
    {
        // 1. Ваша строка подключения (измените название сервера на свой, если нужно)
        public static string ConnectionString = @"Data Source=UMUTAI;Initial Catalog=Командная-разработка;TrustServerCertificate=True;Integrated Security=True;TrustServerCertificate=True;";

        // 2. Данные текущего игрока (заполнятся при логине)
        public static int PlayerId;
        public static string Nickname;
        public static decimal CurrentBalance;
        public static int PlayerLevel;

    }
}
