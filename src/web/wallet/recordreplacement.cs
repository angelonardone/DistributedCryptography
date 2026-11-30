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
   public class recordreplacement : GXProcedure
   {
      public recordreplacement( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public recordreplacement( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_transactionFileName ,
                           string aP1_oldTxId ,
                           string aP2_newTxId ,
                           GxSimpleCollection<string> aP3_spentOutpoints ,
                           out string aP4_error )
      {
         this.AV19transactionFileName = aP0_transactionFileName;
         this.AV14oldTxId = aP1_oldTxId;
         this.AV13newTxId = aP2_newTxId;
         this.AV17spentOutpoints = aP3_spentOutpoints;
         this.AV9error = "" ;
         initialize();
         ExecuteImpl();
         aP4_error=this.AV9error;
      }

      public string executeUdp( string aP0_transactionFileName ,
                                string aP1_oldTxId ,
                                string aP2_newTxId ,
                                GxSimpleCollection<string> aP3_spentOutpoints )
      {
         execute(aP0_transactionFileName, aP1_oldTxId, aP2_newTxId, aP3_spentOutpoints, out aP4_error);
         return AV9error ;
      }

      public void executeSubmit( string aP0_transactionFileName ,
                                 string aP1_oldTxId ,
                                 string aP2_newTxId ,
                                 GxSimpleCollection<string> aP3_spentOutpoints ,
                                 out string aP4_error )
      {
         this.AV19transactionFileName = aP0_transactionFileName;
         this.AV14oldTxId = aP1_oldTxId;
         this.AV13newTxId = aP2_newTxId;
         this.AV17spentOutpoints = aP3_spentOutpoints;
         this.AV9error = "" ;
         SubmitImpl();
         aP4_error=this.AV9error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV18StoredTransactions.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  AV19transactionFileName, out  AV9error), null);
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV9error)) )
         {
            cleanup();
            if (true) return;
         }
         AV12label = "";
         AV21GXV1 = 1;
         while ( AV21GXV1 <= AV18StoredTransactions.gxTpr_Transaction.Count )
         {
            AV20TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV18StoredTransactions.gxTpr_Transaction.Item(AV21GXV1));
            if ( ( StringUtil.StrCmp(StringUtil.Trim( AV20TransactionItem.gxTpr_Usedin.gxTpr_Transactionid), StringUtil.Trim( AV14oldTxId)) == 0 ) && String.IsNullOrEmpty(StringUtil.RTrim( AV12label)) )
            {
               AV12label = StringUtil.Trim( AV20TransactionItem.gxTpr_Description);
            }
            AV21GXV1 = (int)(AV21GXV1+1);
         }
         AV11keptStored = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
         AV22GXV2 = 1;
         while ( AV22GXV2 <= AV18StoredTransactions.gxTpr_Transaction.Count )
         {
            AV20TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV18StoredTransactions.gxTpr_Transaction.Item(AV22GXV2));
            if ( StringUtil.StrCmp(StringUtil.Trim( AV20TransactionItem.gxTpr_Transactionid), StringUtil.Trim( AV14oldTxId)) != 0 )
            {
               AV16outpoint = StringUtil.Trim( AV20TransactionItem.gxTpr_Transactionid) + ":" + StringUtil.Trim( StringUtil.Str( (decimal)(AV20TransactionItem.gxTpr_N), 18, 0));
               AV10isInput = false;
               AV23GXV3 = 1;
               while ( AV23GXV3 <= AV17spentOutpoints.Count )
               {
                  AV15oneOutpoint = ((string)AV17spentOutpoints.Item(AV23GXV3));
                  if ( StringUtil.StrCmp(StringUtil.Trim( AV15oneOutpoint), StringUtil.Trim( AV16outpoint)) == 0 )
                  {
                     AV10isInput = true;
                     if (true) break;
                  }
                  AV23GXV3 = (int)(AV23GXV3+1);
               }
               if ( AV10isInput )
               {
                  AV20TransactionItem.gxTpr_Usedin.gxTpr_Transactionid = StringUtil.Trim( AV13newTxId);
                  AV20TransactionItem.gxTpr_Usedin.gxTpr_Datetime = DateTimeUtil.Now( context);
                  AV20TransactionItem.gxTpr_Usedin.gxTpr_Dropped = false;
                  AV20TransactionItem.gxTpr_Usedin.gxTpr_Usedto.Clear();
                  if ( String.IsNullOrEmpty(StringUtil.RTrim( AV20TransactionItem.gxTpr_Description)) )
                  {
                     AV20TransactionItem.gxTpr_Description = AV12label;
                  }
               }
               else
               {
                  if ( StringUtil.StrCmp(StringUtil.Trim( AV20TransactionItem.gxTpr_Usedin.gxTpr_Transactionid), StringUtil.Trim( AV14oldTxId)) == 0 )
                  {
                     AV20TransactionItem.gxTpr_Usedin.gxTpr_Transactionid = "";
                     AV20TransactionItem.gxTpr_Usedin.gxTpr_Datetime = AV8emptyDateTime;
                     AV20TransactionItem.gxTpr_Usedin.gxTpr_Dropped = false;
                     AV20TransactionItem.gxTpr_Usedin.gxTpr_Usedto.Clear();
                  }
               }
               AV11keptStored.gxTpr_Transaction.Add(AV20TransactionItem, 0);
            }
            AV22GXV2 = (int)(AV22GXV2+1);
         }
         GXt_char1 = AV9error;
         new GeneXus.Programs.wallet.savejsonencfile(context ).execute(  AV19transactionFileName,  AV11keptStored.ToJSonString(false, true), out  GXt_char1) ;
         AV9error = GXt_char1;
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
         AV9error = "";
         AV18StoredTransactions = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
         AV12label = "";
         AV20TransactionItem = new GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem(context);
         AV11keptStored = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
         AV16outpoint = "";
         AV15oneOutpoint = "";
         AV8emptyDateTime = (DateTime)(DateTime.MinValue);
         GXt_char1 = "";
         /* GeneXus formulas. */
      }

      private int AV21GXV1 ;
      private int AV22GXV2 ;
      private int AV23GXV3 ;
      private string AV19transactionFileName ;
      private string AV14oldTxId ;
      private string AV13newTxId ;
      private string AV9error ;
      private string GXt_char1 ;
      private DateTime AV8emptyDateTime ;
      private bool AV10isInput ;
      private string AV12label ;
      private string AV16outpoint ;
      private string AV15oneOutpoint ;
      private GxSimpleCollection<string> AV17spentOutpoints ;
      private GeneXus.Programs.wallet.SdtStoredTransactions AV18StoredTransactions ;
      private GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem AV20TransactionItem ;
      private GeneXus.Programs.wallet.SdtStoredTransactions AV11keptStored ;
      private string aP4_error ;
   }

}
