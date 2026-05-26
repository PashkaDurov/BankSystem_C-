using System;
using System.Collections.Generic;
using System.IO;
using BankSystem.Models;
using BankSystem.Models;

namespace BankSystem.Services
{
    public static class FileService
    {
        static string dataPath = "Data";

        public static void CreateDataDirectory()
        {
            if (!Directory.Exists(dataPath))
                Directory.CreateDirectory(dataPath);
        }

        public static void SaveClients(List<Client> clients)
        {
            using (BinaryWriter w = new BinaryWriter(File.Open(Path.Combine(dataPath, "clients.dat"), FileMode.Create)))
            {
                w.Write(clients.Count);
                foreach (var c in clients)
                {
                    w.Write(c.Id);
                    w.Write(c.Imya ?? "");
                    w.Write(c.Familiya ?? "");
                    w.Write(c.Pasport ?? "");
                    w.Write(c.Telefon ?? "");
                    w.Write(c.IsBlocked);
                }
            }
        }

        public static List<Client> LoadClients(ref int counter)
        {
            List<Client> list = new List<Client>();
            string p = Path.Combine(dataPath, "clients.dat");
            if (!File.Exists(p)) return list;
            using (BinaryReader r = new BinaryReader(File.Open(p, FileMode.Open)))
            {
                int count = r.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    list.Add(new Client
                    {
                        Id = r.ReadInt32(),
                        Imya = r.ReadString(),
                        Familiya = r.ReadString(),
                        Pasport = r.ReadString(),
                        Telefon = r.ReadString(),
                        IsBlocked = r.ReadBoolean()
                    });
                    if (list[i].Id >= counter) counter = list[i].Id + 1;
                }
            }
            return list;
        }

        public static void SaveAccounts(List<BankAccount> accounts)
        {
            using (BinaryWriter w = new BinaryWriter(File.Open(Path.Combine(dataPath, "accounts.dat"), FileMode.Create)))
            {
                w.Write(accounts.Count);
                foreach (var a in accounts)
                {
                    w.Write(a.AccountId);
                    w.Write(a.ClientId);
                    w.Write(a.Balance);
                    w.Write(a.Valuta ?? "");
                    w.Write(a.IsBlocked);
                }
            }
        }

        public static List<BankAccount> LoadAccounts(ref int counter)
        {
            List<BankAccount> list = new List<BankAccount>();
            string p = Path.Combine(dataPath, "accounts.dat");
            if (!File.Exists(p)) return list;
            using (BinaryReader r = new BinaryReader(File.Open(p, FileMode.Open)))
            {
                int count = r.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    list.Add(new BankAccount
                    {
                        AccountId = r.ReadInt32(),
                        ClientId = r.ReadInt32(),
                        Balance = r.ReadDecimal(),
                        Valuta = r.ReadString(),
                        IsBlocked = r.ReadBoolean()
                    });
                    if (list[i].AccountId >= counter) counter = list[i].AccountId + 1;
                }
            }
            return list;
        }

        public static void SaveTransactions(List<Transaction> transactions)
        {
            using (BinaryWriter w = new BinaryWriter(File.Open(Path.Combine(dataPath, "transactions.dat"), FileMode.Create)))
            {
                w.Write(transactions.Count);
                foreach (var t in transactions)
                {
                    w.Write(t.TransactionId);
                    w.Write(t.AccountId);
                    w.Write(t.Tip ?? "");
                    w.Write(t.Summa);
                    w.Write(t.Data.Ticks);
                    w.Write(t.Opisanie ?? "");
                }
            }
        }

        public static List<Transaction> LoadTransactions(ref int counter)
        {
            List<Transaction> list = new List<Transaction>();
            string p = Path.Combine(dataPath, "transactions.dat");
            if (!File.Exists(p)) return list;
            using (BinaryReader r = new BinaryReader(File.Open(p, FileMode.Open)))
            {
                int count = r.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    list.Add(new Transaction
                    {
                        TransactionId = r.ReadInt32(),
                        AccountId = r.ReadInt32(),
                        Tip = r.ReadString(),
                        Summa = r.ReadDecimal(),
                        Data = new DateTime(r.ReadInt64()),
                        Opisanie = r.ReadString()
                    });
                    if (list[i].TransactionId >= counter) counter = list[i].TransactionId + 1;
                }
            }
            return list;
        }

        public static void SaveBlackList(List<BlackListRecord> blackList)
        {
            using (BinaryWriter w = new BinaryWriter(File.Open(Path.Combine(dataPath, "blacklist.dat"), FileMode.Create)))
            {
                w.Write(blackList.Count);
                foreach (var b in blackList)
                {
                    w.Write(b.RecordId);
                    w.Write(b.ClientId);
                    w.Write(b.Prichina ?? "");
                    w.Write(b.DataBlokirovki.Ticks);
                }
            }
        }

        public static List<BlackListRecord> LoadBlackList(ref int counter)
        {
            List<BlackListRecord> list = new List<BlackListRecord>();
            string p = Path.Combine(dataPath, "blacklist.dat");
            if (!File.Exists(p)) return list;
            using (BinaryReader r = new BinaryReader(File.Open(p, FileMode.Open)))
            {
                int count = r.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    list.Add(new BlackListRecord
                    {
                        RecordId = r.ReadInt32(),
                        ClientId = r.ReadInt32(),
                        Prichina = r.ReadString(),
                        DataBlokirovki = new DateTime(r.ReadInt64())
                    });
                    if (list[i].RecordId >= counter) counter = list[i].RecordId + 1;
                }
            }
            return list;
        }
    }
}