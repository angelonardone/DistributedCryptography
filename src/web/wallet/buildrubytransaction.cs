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
   public class buildrubytransaction : GXProcedure
   {
      public buildrubytransaction( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public buildrubytransaction( IGxContext context )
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
         this.AV27sendAllCoins = aP0_sendAllCoins;
         this.AV29transactionFee = aP1_transactionFee;
         this.AV19networkType = aP2_networkType;
         this.AV30transactionsToSend = aP3_transactionsToSend;
         this.AV17inSendCoins = aP4_inSendCoins;
         this.AV28sendTo = aP5_sendTo;
         this.AV23returnTo = aP6_returnTo;
         this.AV31virtualSize = 0 ;
         this.AV13hexTransaction = "" ;
         this.AV11error = "" ;
         initialize();
         ExecuteImpl();
         aP7_virtualSize=this.AV31virtualSize;
         aP8_hexTransaction=this.AV13hexTransaction;
         aP9_error=this.AV11error;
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
         return AV11error ;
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
         this.AV27sendAllCoins = aP0_sendAllCoins;
         this.AV29transactionFee = aP1_transactionFee;
         this.AV19networkType = aP2_networkType;
         this.AV30transactionsToSend = aP3_transactionsToSend;
         this.AV17inSendCoins = aP4_inSendCoins;
         this.AV28sendTo = aP5_sendTo;
         this.AV23returnTo = aP6_returnTo;
         this.AV31virtualSize = 0 ;
         this.AV13hexTransaction = "" ;
         this.AV11error = "" ;
         SubmitImpl();
         aP7_virtualSize=this.AV31virtualSize;
         aP8_hexTransaction=this.AV13hexTransaction;
         aP9_error=this.AV11error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_SdtWallet1 = AV32wallet;
         new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
         AV32wallet = GXt_SdtWallet1;
         GXt_char2 = AV11error;
         new GeneXus.Programs.wallet.planwalletpayment(context ).execute(  AV27sendAllCoins,  AV29transactionFee,  AV19networkType,  AV30transactionsToSend,  AV17inSendCoins,  AV28sendTo,  AV23returnTo, out  AV33plan, out  GXt_char2) ;
         AV11error = GXt_char2;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
         {
            cleanup();
            if (true) return;
         }
         AV36walletTypeText = AV32wallet.gxTpr_Wallettype;
         AV34result.FromJSonString(AV35walletSpend.signwithruby(StringUtil.Trim( AV32wallet.gxTpr_Rubydevice), AV33plan, AV36walletTypeText), null);
         if ( AV34result.gxTpr_Success )
         {
            AV13hexTransaction = AV34result.gxTpr_Hextransaction;
            AV31virtualSize = AV34result.gxTpr_Virtualsize;
         }
         else
         {
            AV11error = StringUtil.Trim( AV34result.gxTpr_Error);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
            {
               AV11error = "Ruby did not sign the payment";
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
         AV13hexTransaction = "";
         AV11error = "";
         AV32wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_char2 = "";
         AV33plan = "";
         AV36walletTypeText = "";
         AV34result = new GeneXus.Programs.wallet.SdtWalletSpendResult(context);
         AV35walletSpend = new GeneXus.Programs.distributedcryptographylib.SdtWalletSpend(context);
         /* GeneXus formulas. */
      }

      private long AV31virtualSize ;
      private decimal AV29transactionFee ;
      private decimal AV17inSendCoins ;
      private string AV19networkType ;
      private string AV28sendTo ;
      private string AV23returnTo ;
      private string AV11error ;
      private string GXt_char2 ;
      private bool AV27sendAllCoins ;
      private string AV13hexTransaction ;
      private string AV33plan ;
      private string AV36walletTypeText ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> AV30transactionsToSend ;
      private GeneXus.Programs.wallet.SdtWallet AV32wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GeneXus.Programs.wallet.SdtWalletSpendResult AV34result ;
      private GeneXus.Programs.distributedcryptographylib.SdtWalletSpend AV35walletSpend ;
      private long aP7_virtualSize ;
      private string aP8_hexTransaction ;
      private string aP9_error ;
   }

}
