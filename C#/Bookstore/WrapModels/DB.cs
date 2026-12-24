using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using Bookstore.Models;

namespace Bookstore.WrapModels
{
    public delegate void ReloadDataHandeler();
    public static class DB
    {
        public static DBContext Context { get; private set; } = new DBContext();
        public static event ReloadDataHandeler OnCntextReload;
        public static event ReloadDataHandeler OnCntextUpdate;
        public static bool BeginTransaction(Func<bool> transaction)
        {
            using var dbTransaction = Context.Database.BeginTransaction();
            bool showMessage = true;
            try
            {
                if (transaction() == false)
                {
                    showMessage = false;
                    throw new Exception();
                }
                Context.SaveChanges();
                dbTransaction.Commit();
                OnCntextUpdate?.Invoke();
                return true;
            }
            catch (Exception ex)
            {
                if(showMessage)
                    MessageBox.Show(ex.Message,"Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);
                dbTransaction.Rollback();
                ContextReload();
                return false;

            }
        }

        private static void ContextReload()
        {
            Context.Dispose();
            Context = new DBContext();
            OnCntextReload?.Invoke();
            OnCntextUpdate?.Invoke();

        }
    }
}
