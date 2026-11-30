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
   public class getanytransactionhex : GXProcedure
   {
      public getanytransactionhex( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public getanytransactionhex( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_transactionFileName ,
                           string aP1_transactionId ,
                           out string aP2_hex ,
                           out string aP3_error )
      {
         this.AV14transactionFileName = aP0_transactionFileName;
         this.AV15transactionId = aP1_transactionId;
         this.AV10hex = "" ;
         this.AV9error = "" ;
         initialize();
         ExecuteImpl();
         aP2_hex=this.AV10hex;
         aP3_error=this.AV9error;
      }

      public string executeUdp( string aP0_transactionFileName ,
                                string aP1_transactionId ,
                                out string aP2_hex )
      {
         execute(aP0_transactionFileName, aP1_transactionId, out aP2_hex, out aP3_error);
         return AV9error ;
      }

      public void executeSubmit( string aP0_transactionFileName ,
                                 string aP1_transactionId ,
                                 out string aP2_hex ,
                                 out string aP3_error )
      {
         this.AV14transactionFileName = aP0_transactionFileName;
         this.AV15transactionId = aP1_transactionId;
         this.AV10hex = "" ;
         this.AV9error = "" ;
         SubmitImpl();
         aP2_hex=this.AV10hex;
         aP3_error=this.AV9error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV10hex = "";
         new GeneXus.Programs.sudodb.getrawtransactionfromdb(context ).execute(  StringUtil.Trim( AV15transactionId), out  AV10hex, out  AV9error) ;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV10hex)) )
         {
            AV9error = "";
            cleanup();
            if (true) return;
         }
         AV13sentTransactions.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  StringUtil.Trim( AV14transactionFileName)+".sent", out  AV9error), null);
         AV16GXV1 = 1;
         while ( AV16GXV1 <= AV13sentTransactions.gxTpr_Transaction.Count )
         {
            AV12sentItem = ((GeneXus.Programs.wallet.SdtSentTransactions_TransactionItem)AV13sentTransactions.gxTpr_Transaction.Item(AV16GXV1));
            if ( StringUtil.StrCmp(StringUtil.Trim( AV12sentItem.gxTpr_Transactionid), StringUtil.Trim( AV15transactionId)) == 0 )
            {
               AV10hex = StringUtil.Trim( AV12sentItem.gxTpr_Hex);
            }
            AV16GXV1 = (int)(AV16GXV1+1);
         }
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV10hex)) )
         {
            AV9error = "";
            cleanup();
            if (true) return;
         }
         GXt_char1 = AV9error;
         new GeneXus.Programs.electrum.get_transaction(context ).execute(  StringUtil.Trim( AV15transactionId),  20, out  AV11messageResponse, out  GXt_char1) ;
         AV9error = GXt_char1;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV9error)) )
         {
            AV8electrumRespGetTransactionId.FromJSonString(AV11messageResponse, null);
            AV10hex = StringUtil.Trim( AV8electrumRespGetTransactionId.gxTpr_Result.gxTpr_Hex);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV10hex)) )
            {
               AV9error = "The transaction " + StringUtil.Trim( AV15transactionId) + " is not known";
            }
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
         AV10hex = "";
         AV9error = "";
         AV13sentTransactions = new GeneXus.Programs.wallet.SdtSentTransactions(context);
         AV12sentItem = new GeneXus.Programs.wallet.SdtSentTransactions_TransactionItem(context);
         GXt_char1 = "";
         AV11messageResponse = "";
         AV8electrumRespGetTransactionId = new GeneXus.Programs.electrum.SdtelectrumRespGetTransactionId(context);
         /* GeneXus formulas. */
      }

      private int AV16GXV1 ;
      private string AV14transactionFileName ;
      private string AV15transactionId ;
      private string AV9error ;
      private string GXt_char1 ;
      private string AV10hex ;
      private string AV11messageResponse ;
      private GeneXus.Programs.wallet.SdtSentTransactions AV13sentTransactions ;
      private GeneXus.Programs.wallet.SdtSentTransactions_TransactionItem AV12sentItem ;
      private GeneXus.Programs.electrum.SdtelectrumRespGetTransactionId AV8electrumRespGetTransactionId ;
      private string aP2_hex ;
      private string aP3_error ;
   }

}
