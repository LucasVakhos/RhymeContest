using System;
using System.Collections.Generic;
using System.Text;

namespace RhymeContest.Importer
{
    public sealed class FirebirdImportOptions
    {
        public string DefaultDatabasePath { get; set; } = @"E:\work\RM\db\RHYME_MACHINE.FDB";
        public string User { get; set; } = "SYSDBA";
        public string Password { get; set; } = "masterkey";
        public string DataSource { get; set; } = "localhost";
        public int Port { get; set; } = 3050;
        public string Charset { get; set; } = "WIN1251";
    }
}
