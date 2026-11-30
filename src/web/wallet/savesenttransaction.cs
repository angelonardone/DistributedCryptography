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
   public class savesenttransaction : GXProcedure
   {
      public savesenttransaction( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public savesenttransaction( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_transactionFileName ,
                           string aP1_transactionId ,
                           string aP2_hex ,
                           string aP3_kind ,
                           string aP4_replaces ,
                           out string aP5_error )
      {
         this.AV16transactionFileName = aP0_transactionFileName;
         this.AV17transactionId = aP1_transactionId;
         this.AV10hex = aP2_hex;
         this.AV11kind = aP3_kind;
         this.AV12replaces = aP4_replaces;
         this.AV8error = "" ;
         initialize();
         ExecuteImpl();
         aP5_error=this.AV8error;
      }

      public string executeUdp( string aP0_transactionFileName ,
                                string aP1_transactionId ,
                                string aP2_hex ,
                                string aP3_kind ,
                                string aP4_replaces )
      {
         execute(aP0_transactionFileName, aP1_transactionId, aP2_hex, aP3_kind, aP4_replaces, out aP5_error);
         return AV8error ;
      }

      public void executeSubmit( string aP0_transactionFileName ,
                                 string aP1_transactionId ,
                                 string aP2_hex ,
                                 string aP3_kind ,
                                 string aP4_replaces ,
                                 out string aP5_error )
      {
         this.AV16transactionFileName = aP0_transactionFileName;
         this.AV17transactionId = aP1_transactionId;
         this.AV10hex = aP2_hex;
         this.AV11kind = aP3_kind;
         this.AV12replaces = aP4_replaces;
         this.AV8error = "" ;
         SubmitImpl();
         aP5_error=this.AV8error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV13sentFileName = StringUtil.Trim( AV16transactionFileName) + ".sent";
         AV15sentTransactions.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  AV13sentFileName, out  AV8error), null);
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
         {
            cleanup();
            if (true) return;
         }
         AV9found = false;
         AV18GXV1 = 1;
         while ( AV18GXV1 <= AV15sentTransactions.gxTpr_Transaction.Count )
         {
            AV14sentItem = ((GeneXus.Programs.wallet.SdtSentTransactions_TransactionItem)AV15sentTransactions.gxTpr_Transaction.Item(AV18GXV1));
            if ( StringUtil.StrCmp(StringUtil.Trim( AV14sentItem.gxTpr_Transactionid), StringUtil.Trim( AV17transactionId)) == 0 )
            {
               AV14sentItem.gxTpr_Hex = StringUtil.Trim( AV10hex);
               AV9found = true;
            }
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV12replaces)) && ( StringUtil.StrCmp(StringUtil.Trim( AV14sentItem.gxTpr_Transactionid), StringUtil.Trim( AV12replaces)) == 0 ) )
            {
               AV14sentItem.gxTpr_Replacedby = StringUtil.Trim( AV17transactionId);
            }
            AV18GXV1 = (int)(AV18GXV1+1);
         }
         if ( ! AV9found )
         {
            AV14sentItem = new GeneXus.Programs.wallet.SdtSentTransactions_TransactionItem(context);
            AV14sentItem.gxTpr_Transactionid = StringUtil.Trim( AV17transactionId);
            AV14sentItem.gxTpr_Hex = StringUtil.Trim( AV10hex);
            AV14sentItem.gxTpr_Datetime = DateTimeUtil.Now( context);
            AV14sentItem.gxTpr_Kind = StringUtil.Trim( AV11kind);
            AV14sentItem.gxTpr_Replaces = StringUtil.Trim( AV12replaces);
            AV15sentTransactions.gxTpr_Transaction.Add(AV14sentItem, 0);
         }
         GXt_char1 = AV8error;
         new GeneXus.Programs.wallet.savejsonencfile(context ).execute(  AV13sentFileName,  AV15sentTransactions.ToJSonString(false, true), out  GXt_char1) ;
         AV8error = GXt_char1;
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
         AV8error = "";
         AV13sentFileName = "";
         AV15sentTransactions = new GeneXus.Programs.wallet.SdtSentTransactions(context);
         AV14sentItem = new GeneXus.Programs.wallet.SdtSentTransactions_TransactionItem(context);
         GXt_char1 = "";
         /* GeneXus formulas. */
      }

      private int AV18GXV1 ;
      private string AV16transactionFileName ;
      private string AV17transactionId ;
      private string AV11kind ;
      private string AV12replaces ;
      private string AV8error ;
      private string AV13sentFileName ;
      private string GXt_char1 ;
      private bool AV9found ;
      private string AV10hex ;
      private GeneXus.Programs.wallet.SdtSentTransactions AV15sentTransactions ;
      private GeneXus.Programs.wallet.SdtSentTransactions_TransactionItem AV14sentItem ;
      private string aP5_error ;
   }

}
