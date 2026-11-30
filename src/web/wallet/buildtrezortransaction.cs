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
   public class buildtrezortransaction : GXProcedure
   {
      public buildtrezortransaction( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public buildtrezortransaction( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( bool aP0_sendAllCoins ,
                           decimal aP1_transactionFee ,
                           string aP2_networkType ,
                           GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP3_transactionsToSend ,
                           decimal aP4_inSendCoins ,
                           string aP5_sendTo ,
                           string aP6_returnTo ,
                           out long aP7_virtualSize ,
                           out string aP8_hexTransaction ,
                           out string aP9_error )
      {
         this.AV13sendAllCoins = aP0_sendAllCoins;
         this.AV15transactionFee = aP1_transactionFee;
         this.AV11networkType = aP2_networkType;
         this.AV16transactionsToSend = aP3_transactionsToSend;
         this.AV10inSendCoins = aP4_inSendCoins;
         this.AV14sendTo = aP5_sendTo;
         this.AV12returnTo = aP6_returnTo;
         this.AV17virtualSize = 0 ;
         this.AV9hexTransaction = "" ;
         this.AV8error = "" ;
         initialize();
         ExecuteImpl();
         aP7_virtualSize=this.AV17virtualSize;
         aP8_hexTransaction=this.AV9hexTransaction;
         aP9_error=this.AV8error;
      }

      public string executeUdp( bool aP0_sendAllCoins ,
                                decimal aP1_transactionFee ,
                                string aP2_networkType ,
                                GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP3_transactionsToSend ,
                                decimal aP4_inSendCoins ,
                                string aP5_sendTo ,
                                string aP6_returnTo ,
                                out long aP7_virtualSize ,
                                out string aP8_hexTransaction )
      {
         execute(aP0_sendAllCoins, aP1_transactionFee, aP2_networkType, aP3_transactionsToSend, aP4_inSendCoins, aP5_sendTo, aP6_returnTo, out aP7_virtualSize, out aP8_hexTransaction, out aP9_error);
         return AV8error ;
      }

      public void executeSubmit( bool aP0_sendAllCoins ,
                                 decimal aP1_transactionFee ,
                                 string aP2_networkType ,
                                 GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP3_transactionsToSend ,
                                 decimal aP4_inSendCoins ,
                                 string aP5_sendTo ,
                                 string aP6_returnTo ,
                                 out long aP7_virtualSize ,
                                 out string aP8_hexTransaction ,
                                 out string aP9_error )
      {
         this.AV13sendAllCoins = aP0_sendAllCoins;
         this.AV15transactionFee = aP1_transactionFee;
         this.AV11networkType = aP2_networkType;
         this.AV16transactionsToSend = aP3_transactionsToSend;
         this.AV10inSendCoins = aP4_inSendCoins;
         this.AV14sendTo = aP5_sendTo;
         this.AV12returnTo = aP6_returnTo;
         this.AV17virtualSize = 0 ;
         this.AV9hexTransaction = "" ;
         this.AV8error = "" ;
         SubmitImpl();
         aP7_virtualSize=this.AV17virtualSize;
         aP8_hexTransaction=this.AV9hexTransaction;
         aP9_error=this.AV8error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_SdtWallet1 = AV18wallet;
         new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
         AV18wallet = GXt_SdtWallet1;
         GXt_char2 = AV8error;
         new GeneXus.Programs.wallet.planwalletpayment(context ).execute(  AV13sendAllCoins,  AV15transactionFee,  AV11networkType,  AV16transactionsToSend,  AV10inSendCoins,  AV14sendTo,  AV12returnTo, out  AV20plan, out  GXt_char2) ;
         AV8error = GXt_char2;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
         {
            cleanup();
            if (true) return;
         }
         AV19walletTypeText = AV18wallet.gxTpr_Wallettype;
         AV21result.FromJSonString(AV22walletSpend.signwithtrezor(StringUtil.Trim( AV18wallet.gxTpr_Trezordevice), AV20plan, AV19walletTypeText), null);
         if ( AV21result.gxTpr_Success )
         {
            AV9hexTransaction = AV21result.gxTpr_Hextransaction;
            AV17virtualSize = AV21result.gxTpr_Virtualsize;
         }
         else
         {
            AV8error = StringUtil.Trim( AV21result.gxTpr_Error);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
            {
               AV8error = "The Trezor did not sign the payment";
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
         AV9hexTransaction = "";
         AV8error = "";
         AV18wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_char2 = "";
         AV20plan = "";
         AV19walletTypeText = "";
         AV21result = new GeneXus.Programs.wallet.SdtWalletSpendResult(context);
         AV22walletSpend = new GeneXus.Programs.distributedcryptographylib.SdtWalletSpend(context);
         /* GeneXus formulas. */
      }

      private long AV17virtualSize ;
      private decimal AV15transactionFee ;
      private decimal AV10inSendCoins ;
      private string AV11networkType ;
      private string AV14sendTo ;
      private string AV12returnTo ;
      private string AV8error ;
      private string GXt_char2 ;
      private bool AV13sendAllCoins ;
      private string AV9hexTransaction ;
      private string AV20plan ;
      private string AV19walletTypeText ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> AV16transactionsToSend ;
      private GeneXus.Programs.wallet.SdtWallet AV18wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GeneXus.Programs.wallet.SdtWalletSpendResult AV21result ;
      private GeneXus.Programs.distributedcryptographylib.SdtWalletSpend AV22walletSpend ;
      private long aP7_virtualSize ;
      private string aP8_hexTransaction ;
      private string aP9_error ;
   }

}
