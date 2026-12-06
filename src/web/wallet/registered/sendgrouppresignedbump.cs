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
namespace GeneXus.Programs.wallet.registered {
   public class sendgrouppresignedbump : GXProcedure
   {
      public sendgrouppresignedbump( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public sendgrouppresignedbump( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( Guid aP0_groupId ,
                           string aP1_transactionId ,
                           out string aP2_newTxId ,
                           out string aP3_errorTitle ,
                           out string aP4_error )
      {
         this.AV16groupId = aP0_groupId;
         this.AV21transactionId = aP1_transactionId;
         this.AV17newTxId = "" ;
         this.AV15errorTitle = "" ;
         this.AV14error = "" ;
         initialize();
         ExecuteImpl();
         aP2_newTxId=this.AV17newTxId;
         aP3_errorTitle=this.AV15errorTitle;
         aP4_error=this.AV14error;
      }

      public string executeUdp( Guid aP0_groupId ,
                                string aP1_transactionId ,
                                out string aP2_newTxId ,
                                out string aP3_errorTitle )
      {
         execute(aP0_groupId, aP1_transactionId, out aP2_newTxId, out aP3_errorTitle, out aP4_error);
         return AV14error ;
      }

      public void executeSubmit( Guid aP0_groupId ,
                                 string aP1_transactionId ,
                                 out string aP2_newTxId ,
                                 out string aP3_errorTitle ,
                                 out string aP4_error )
      {
         this.AV16groupId = aP0_groupId;
         this.AV21transactionId = aP1_transactionId;
         this.AV17newTxId = "" ;
         this.AV15errorTitle = "" ;
         this.AV14error = "" ;
         SubmitImpl();
         aP2_newTxId=this.AV17newTxId;
         aP3_errorTitle=this.AV15errorTitle;
         aP4_error=this.AV14error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         new GeneXus.Programs.wallet.registered.getgrouppresignedbump(context ).execute(  AV16groupId,  AV21transactionId,  true, out  AV11bumpFee, out  AV12bumpHex, out  AV13bumpTxId, out  AV19spentOutpoints, out  AV14error) ;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV14error)) )
         {
            AV15errorTitle = "The higher fee could not be prepared: ";
            cleanup();
            if (true) return;
         }
         if ( ( AV11bumpFee <= Convert.ToDecimal( 0 )) || String.IsNullOrEmpty(StringUtil.RTrim( AV12bumpHex)) )
         {
            AV15errorTitle = "There is no higher fee for this payment";
            AV14error = "The group did not sign a higher fee for it, or it was already sent";
            cleanup();
            if (true) return;
         }
         new GeneXus.Programs.wallet.sendrawtransaction(context ).execute(  AV12bumpHex, out  AV17newTxId, out  AV14error) ;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV14error)) )
         {
            if ( StringUtil.StringSearch( StringUtil.Lower( AV14error), "already", 1) > 0 )
            {
               AV14error = "";
               AV17newTxId = AV13bumpTxId;
            }
            else
            {
               AV15errorTitle = "The network did not accept the higher fee: ";
               cleanup();
               if (true) return;
            }
         }
         new GeneXus.Programs.wallet.getaddresscontext(context ).execute(  AV16groupId, out  AV20transactionFileName, out  AV18requestsFileName, out  AV9receivingType, out  AV8changeType) ;
         GXt_char1 = AV14error;
         new GeneXus.Programs.wallet.recordsentoutputs(context ).execute(  AV20transactionFileName,  AV17newTxId,  AV12bumpHex, out  GXt_char1) ;
         AV14error = GXt_char1;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV14error)) )
         {
            GXt_char1 = AV14error;
            new GeneXus.Programs.wallet.recordreplacement(context ).execute(  AV20transactionFileName,  AV21transactionId,  AV17newTxId,  AV19spentOutpoints, out  GXt_char1) ;
            AV14error = GXt_char1;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV14error)) )
         {
            GXt_char1 = AV14error;
            new GeneXus.Programs.wallet.recordsentoutputs(context ).execute(  AV20transactionFileName,  AV17newTxId,  AV12bumpHex, out  GXt_char1) ;
            AV14error = GXt_char1;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV14error)) )
         {
            GXt_char1 = AV14error;
            new GeneXus.Programs.wallet.savesenttransaction(context ).execute(  AV20transactionFileName,  AV17newTxId,  AV12bumpHex,  "bump",  AV21transactionId, out  GXt_char1) ;
            AV14error = GXt_char1;
         }
         new GeneXus.Programs.sudodb.removetransaction(context ).execute(  AV21transactionId, out  AV10auxError) ;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV14error)) )
         {
            AV15errorTitle = "The higher fee was sent, but the wallet could not record it: ";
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
         AV17newTxId = "";
         AV15errorTitle = "";
         AV14error = "";
         AV12bumpHex = "";
         AV13bumpTxId = "";
         AV19spentOutpoints = new GxSimpleCollection<string>();
         AV20transactionFileName = "";
         AV18requestsFileName = "";
         GXt_char1 = "";
         AV10auxError = "";
         /* GeneXus formulas. */
      }

      private short AV9receivingType ;
      private short AV8changeType ;
      private decimal AV11bumpFee ;
      private string AV21transactionId ;
      private string AV17newTxId ;
      private string AV15errorTitle ;
      private string AV14error ;
      private string AV13bumpTxId ;
      private string AV20transactionFileName ;
      private string AV18requestsFileName ;
      private string GXt_char1 ;
      private string AV10auxError ;
      private string AV12bumpHex ;
      private Guid AV16groupId ;
      private GxSimpleCollection<string> AV19spentOutpoints ;
      private string aP2_newTxId ;
      private string aP3_errorTitle ;
      private string aP4_error ;
   }

}
