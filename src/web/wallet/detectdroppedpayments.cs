using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using com.genexus;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.WebControls;
using GeneXus.Http;
using GeneXus.Procedure;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Threading;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
namespace GeneXus.Programs.wallet {
   public class detectdroppedpayments : GXProcedure
   {
      public detectdroppedpayments( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public detectdroppedpayments( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_transactionFileName ,
                           out string aP1_error )
      {
         this.AV24transactionFileName = aP0_transactionFileName;
         this.AV14error = "" ;
         initialize();
         ExecuteImpl();
         aP1_error=this.AV14error;
      }

      public string executeUdp( string aP0_transactionFileName )
      {
         execute(aP0_transactionFileName, out aP1_error);
         return AV14error ;
      }

      public void executeSubmit( string aP0_transactionFileName ,
                                 out string aP1_error )
      {
         this.AV24transactionFileName = aP0_transactionFileName;
         this.AV14error = "" ;
         SubmitImpl();
         aP1_error=this.AV14error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV23StoredTransactions.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  AV24transactionFileName, out  AV14error), null);
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV14error)) )
         {
            cleanup();
            if (true) return;
         }
         AV11dbTransactions.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "DBTrransaction.db", out  AV8auxError), null);
         AV26txids = (GxSimpleCollection<string>)(new GxSimpleCollection<string>());
         AV27GXV1 = 1;
         while ( AV27GXV1 <= AV23StoredTransactions.gxTpr_Transaction.Count )
         {
            AV25TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV23StoredTransactions.gxTpr_Transaction.Item(AV27GXV1));
            AV22oneTxid = StringUtil.Trim( AV25TransactionItem.gxTpr_Usedin.gxTpr_Transactionid);
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV22oneTxid)) && ( StringUtil.StrCmp(AV22oneTxid, "MULTISIGNATURE IN PROGRESS") != 0 ) )
            {
               AV16found = false;
               AV28GXV2 = 1;
               while ( AV28GXV2 <= AV26txids.Count )
               {
                  AV15existingTxid = ((string)AV26txids.Item(AV28GXV2));
                  if ( StringUtil.StrCmp(StringUtil.Trim( AV15existingTxid), AV22oneTxid) == 0 )
                  {
                     AV16found = true;
                     if (true) break;
                  }
                  AV28GXV2 = (int)(AV28GXV2+1);
               }
               if ( ! AV16found )
               {
                  AV26txids.Add(AV22oneTxid, 0);
               }
            }
            AV27GXV1 = (int)(AV27GXV1+1);
         }
         AV9changed = false;
         AV29GXV3 = 1;
         while ( AV29GXV3 <= AV26txids.Count )
         {
            AV22oneTxid = ((string)AV26txids.Item(AV29GXV3));
            AV10confirmed = false;
            AV30GXV4 = 1;
            while ( AV30GXV4 <= AV11dbTransactions.Count )
            {
               AV21oneDbTransaction = ((GeneXus.Programs.sudodb.SdtTransaction)AV11dbTransactions.Item(AV30GXV4));
               if ( ( StringUtil.StrCmp(StringUtil.Trim( AV21oneDbTransaction.gxTpr_Transactionid), StringUtil.Trim( AV22oneTxid)) == 0 ) && ( AV21oneDbTransaction.gxTpr_Confirmations > 0 ) )
               {
                  AV10confirmed = true;
                  if (true) break;
               }
               AV30GXV4 = (int)(AV30GXV4+1);
            }
            if ( ! AV10confirmed )
            {
               AV19messageResponse = "";
               GXt_char1 = AV8auxError;
               new GeneXus.Programs.electrum.get_transaction(context ).execute(  StringUtil.Trim( AV22oneTxid),  20, out  AV19messageResponse, out  GXt_char1) ;
               AV8auxError = GXt_char1;
               AV12decided = false;
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8auxError)) )
               {
                  if ( ( StringUtil.StringSearch( AV19messageResponse, "\"result\"", 1) > 0 ) && ( StringUtil.StringSearch( AV19messageResponse, "\"error\"", 1) == 0 ) )
                  {
                     AV13dropped = false;
                     AV12decided = true;
                  }
                  else
                  {
                     if ( StringUtil.StringSearch( AV19messageResponse, "\"error\"", 1) > 0 )
                     {
                        AV13dropped = true;
                        AV12decided = true;
                     }
                  }
               }
               if ( AV12decided )
               {
                  AV31GXV5 = 1;
                  while ( AV31GXV5 <= AV23StoredTransactions.gxTpr_Transaction.Count )
                  {
                     AV25TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV23StoredTransactions.gxTpr_Transaction.Item(AV31GXV5));
                     if ( ( StringUtil.StrCmp(StringUtil.Trim( AV25TransactionItem.gxTpr_Usedin.gxTpr_Transactionid), StringUtil.Trim( AV22oneTxid)) == 0 ) && ( AV25TransactionItem.gxTpr_Usedin.gxTpr_Dropped != AV13dropped ) )
                     {
                        AV25TransactionItem.gxTpr_Usedin.gxTpr_Dropped = AV13dropped;
                        AV9changed = true;
                     }
                     AV31GXV5 = (int)(AV31GXV5+1);
                  }
                  if ( AV13dropped )
                  {
                     AV17hex = "";
                     new GeneXus.Programs.sudodb.getrawtransactionfromdb(context ).execute(  StringUtil.Trim( AV22oneTxid), out  AV17hex, out  AV8auxError) ;
                     if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV17hex)) )
                     {
                        new GeneXus.Programs.wallet.savesenttransaction(context ).execute(  AV24transactionFileName,  AV22oneTxid,  AV17hex,  "payment",  AV20noTxId, out  AV8auxError) ;
                     }
                     new GeneXus.Programs.sudodb.removetransaction(context ).execute(  AV22oneTxid, out  AV8auxError) ;
                     AV18keptStored = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
                     AV32GXV6 = 1;
                     while ( AV32GXV6 <= AV23StoredTransactions.gxTpr_Transaction.Count )
                     {
                        AV25TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV23StoredTransactions.gxTpr_Transaction.Item(AV32GXV6));
                        if ( StringUtil.StrCmp(StringUtil.Trim( AV25TransactionItem.gxTpr_Transactionid), StringUtil.Trim( AV22oneTxid)) == 0 )
                        {
                           AV9changed = true;
                        }
                        else
                        {
                           AV18keptStored.gxTpr_Transaction.Add(AV25TransactionItem, 0);
                        }
                        AV32GXV6 = (int)(AV32GXV6+1);
                     }
                     AV23StoredTransactions = AV18keptStored;
                  }
               }
            }
            AV29GXV3 = (int)(AV29GXV3+1);
         }
         if ( AV9changed )
         {
            GXt_char1 = AV14error;
            new GeneXus.Programs.wallet.savejsonencfile(context ).execute(  AV24transactionFileName,  AV23StoredTransactions.ToJSonString(false, true), out  GXt_char1) ;
            AV14error = GXt_char1;
         }
         cleanup();
      }

      public override void cleanup( )
      {
         CloseCursors();
         if ( IsMain )
         {
            context.CloseConnections();
         }
         ExitApp();
      }

      public override void initialize( )
      {
         AV14error = "";
         AV23StoredTransactions = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
         AV11dbTransactions = new GXBaseCollection<GeneXus.Programs.sudodb.SdtTransaction>( context, "Transaction", "distributedcryptography");
         AV8auxError = "";
         AV26txids = new GxSimpleCollection<string>();
         AV25TransactionItem = new GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem(context);
         AV22oneTxid = "";
         AV15existingTxid = "";
         AV21oneDbTransaction = new GeneXus.Programs.sudodb.SdtTransaction(context);
         AV19messageResponse = "";
         AV17hex = "";
         AV20noTxId = "";
         AV18keptStored = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
         GXt_char1 = "";
         /* GeneXus formulas. */
      }

      private int AV27GXV1 ;
      private int AV28GXV2 ;
      private int AV29GXV3 ;
      private int AV30GXV4 ;
      private int AV31GXV5 ;
      private int AV32GXV6 ;
      private string AV24transactionFileName ;
      private string AV14error ;
      private string AV8auxError ;
      private string AV20noTxId ;
      private string GXt_char1 ;
      private bool AV16found ;
      private bool AV9changed ;
      private bool AV10confirmed ;
      private bool AV12decided ;
      private bool AV13dropped ;
      private string AV19messageResponse ;
      private string AV17hex ;
      private string AV22oneTxid ;
      private string AV15existingTxid ;
      private GeneXus.Programs.wallet.SdtStoredTransactions AV23StoredTransactions ;
      private GXBaseCollection<GeneXus.Programs.sudodb.SdtTransaction> AV11dbTransactions ;
      private GxSimpleCollection<string> AV26txids ;
      private GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem AV25TransactionItem ;
      private GeneXus.Programs.sudodb.SdtTransaction AV21oneDbTransaction ;
      private GeneXus.Programs.wallet.SdtStoredTransactions AV18keptStored ;
      private string aP1_error ;
   }

}
