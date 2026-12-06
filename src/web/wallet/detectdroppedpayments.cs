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
         AV28GXV1 = 1;
         while ( AV28GXV1 <= AV23StoredTransactions.gxTpr_Transaction.Count )
         {
            AV25TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV23StoredTransactions.gxTpr_Transaction.Item(AV28GXV1));
            AV22oneTxid = StringUtil.Trim( AV25TransactionItem.gxTpr_Usedin.gxTpr_Transactionid);
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV22oneTxid)) && ( StringUtil.StrCmp(AV22oneTxid, "MULTISIGNATURE IN PROGRESS") != 0 ) )
            {
               AV16found = false;
               AV29GXV2 = 1;
               while ( AV29GXV2 <= AV26txids.Count )
               {
                  AV15existingTxid = ((string)AV26txids.Item(AV29GXV2));
                  if ( StringUtil.StrCmp(StringUtil.Trim( AV15existingTxid), AV22oneTxid) == 0 )
                  {
                     AV16found = true;
                     if (true) break;
                  }
                  AV29GXV2 = (int)(AV29GXV2+1);
               }
               if ( ! AV16found )
               {
                  AV26txids.Add(AV22oneTxid, 0);
               }
            }
            AV28GXV1 = (int)(AV28GXV1+1);
         }
         AV9changed = false;
         AV30GXV3 = 1;
         while ( AV30GXV3 <= AV26txids.Count )
         {
            AV22oneTxid = ((string)AV26txids.Item(AV30GXV3));
            AV10confirmed = false;
            AV31GXV4 = 1;
            while ( AV31GXV4 <= AV11dbTransactions.Count )
            {
               AV21oneDbTransaction = ((GeneXus.Programs.sudodb.SdtTransaction)AV11dbTransactions.Item(AV31GXV4));
               if ( ( StringUtil.StrCmp(StringUtil.Trim( AV21oneDbTransaction.gxTpr_Transactionid), StringUtil.Trim( AV22oneTxid)) == 0 ) && ( AV21oneDbTransaction.gxTpr_Confirmations > 0 ) )
               {
                  AV10confirmed = true;
                  if (true) break;
               }
               AV31GXV4 = (int)(AV31GXV4+1);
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
                  AV32GXV5 = 1;
                  while ( AV32GXV5 <= AV23StoredTransactions.gxTpr_Transaction.Count )
                  {
                     AV25TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV23StoredTransactions.gxTpr_Transaction.Item(AV32GXV5));
                     if ( ( StringUtil.StrCmp(StringUtil.Trim( AV25TransactionItem.gxTpr_Usedin.gxTpr_Transactionid), StringUtil.Trim( AV22oneTxid)) == 0 ) && ( AV25TransactionItem.gxTpr_Usedin.gxTpr_Dropped != AV13dropped ) )
                     {
                        AV25TransactionItem.gxTpr_Usedin.gxTpr_Dropped = AV13dropped;
                        AV9changed = true;
                     }
                     AV32GXV5 = (int)(AV32GXV5+1);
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
                     AV33GXV6 = 1;
                     while ( AV33GXV6 <= AV23StoredTransactions.gxTpr_Transaction.Count )
                     {
                        AV25TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV23StoredTransactions.gxTpr_Transaction.Item(AV33GXV6));
                        if ( StringUtil.StrCmp(StringUtil.Trim( AV25TransactionItem.gxTpr_Transactionid), StringUtil.Trim( AV22oneTxid)) == 0 )
                        {
                           AV9changed = true;
                        }
                        else
                        {
                           AV18keptStored.gxTpr_Transaction.Add(AV25TransactionItem, 0);
                        }
                        AV33GXV6 = (int)(AV33GXV6+1);
                     }
                     AV23StoredTransactions = AV18keptStored;
                  }
               }
            }
            AV30GXV3 = (int)(AV30GXV3+1);
         }
         AV27coinTxids = (GxSimpleCollection<string>)(new GxSimpleCollection<string>());
         AV34GXV7 = 1;
         while ( AV34GXV7 <= AV23StoredTransactions.gxTpr_Transaction.Count )
         {
            AV25TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV23StoredTransactions.gxTpr_Transaction.Item(AV34GXV7));
            AV22oneTxid = StringUtil.Trim( AV25TransactionItem.gxTpr_Transactionid);
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV22oneTxid)) && ( StringUtil.StrCmp(AV22oneTxid, "MULTISIGNATURE IN PROGRESS") != 0 ) && ( AV25TransactionItem.gxTpr_Confirmations <= 0 ) )
            {
               AV16found = false;
               AV35GXV8 = 1;
               while ( AV35GXV8 <= AV26txids.Count )
               {
                  AV15existingTxid = ((string)AV26txids.Item(AV35GXV8));
                  if ( StringUtil.StrCmp(StringUtil.Trim( AV15existingTxid), AV22oneTxid) == 0 )
                  {
                     AV16found = true;
                     if (true) break;
                  }
                  AV35GXV8 = (int)(AV35GXV8+1);
               }
               if ( ! AV16found )
               {
                  AV36GXV9 = 1;
                  while ( AV36GXV9 <= AV27coinTxids.Count )
                  {
                     AV15existingTxid = ((string)AV27coinTxids.Item(AV36GXV9));
                     if ( StringUtil.StrCmp(StringUtil.Trim( AV15existingTxid), AV22oneTxid) == 0 )
                     {
                        AV16found = true;
                        if (true) break;
                     }
                     AV36GXV9 = (int)(AV36GXV9+1);
                  }
               }
               if ( ! AV16found )
               {
                  AV27coinTxids.Add(AV22oneTxid, 0);
               }
            }
            AV34GXV7 = (int)(AV34GXV7+1);
         }
         AV37GXV10 = 1;
         while ( AV37GXV10 <= AV27coinTxids.Count )
         {
            AV22oneTxid = ((string)AV27coinTxids.Item(AV37GXV10));
            AV10confirmed = false;
            AV38GXV11 = 1;
            while ( AV38GXV11 <= AV11dbTransactions.Count )
            {
               AV21oneDbTransaction = ((GeneXus.Programs.sudodb.SdtTransaction)AV11dbTransactions.Item(AV38GXV11));
               if ( ( StringUtil.StrCmp(StringUtil.Trim( AV21oneDbTransaction.gxTpr_Transactionid), StringUtil.Trim( AV22oneTxid)) == 0 ) && ( AV21oneDbTransaction.gxTpr_Confirmations > 0 ) )
               {
                  AV10confirmed = true;
                  if (true) break;
               }
               AV38GXV11 = (int)(AV38GXV11+1);
            }
            if ( ! AV10confirmed )
            {
               AV19messageResponse = "";
               GXt_char1 = AV8auxError;
               new GeneXus.Programs.electrum.get_transaction(context ).execute(  StringUtil.Trim( AV22oneTxid),  20, out  AV19messageResponse, out  GXt_char1) ;
               AV8auxError = GXt_char1;
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8auxError)) && ( StringUtil.StringSearch( AV19messageResponse, "\"error\"", 1) > 0 ) )
               {
                  new GeneXus.Programs.sudodb.removetransaction(context ).execute(  AV22oneTxid, out  AV8auxError) ;
                  AV18keptStored = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
                  AV39GXV12 = 1;
                  while ( AV39GXV12 <= AV23StoredTransactions.gxTpr_Transaction.Count )
                  {
                     AV25TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV23StoredTransactions.gxTpr_Transaction.Item(AV39GXV12));
                     if ( StringUtil.StrCmp(StringUtil.Trim( AV25TransactionItem.gxTpr_Transactionid), StringUtil.Trim( AV22oneTxid)) == 0 )
                     {
                        AV9changed = true;
                     }
                     else
                     {
                        AV18keptStored.gxTpr_Transaction.Add(AV25TransactionItem, 0);
                     }
                     AV39GXV12 = (int)(AV39GXV12+1);
                  }
                  AV23StoredTransactions = AV18keptStored;
               }
            }
            AV37GXV10 = (int)(AV37GXV10+1);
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
         AV27coinTxids = new GxSimpleCollection<string>();
         GXt_char1 = "";
         /* GeneXus formulas. */
      }

      private int AV28GXV1 ;
      private int AV29GXV2 ;
      private int AV30GXV3 ;
      private int AV31GXV4 ;
      private int AV32GXV5 ;
      private int AV33GXV6 ;
      private int AV34GXV7 ;
      private int AV35GXV8 ;
      private int AV36GXV9 ;
      private int AV37GXV10 ;
      private int AV38GXV11 ;
      private int AV39GXV12 ;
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
      private GxSimpleCollection<string> AV27coinTxids ;
      private string aP1_error ;
   }

}
