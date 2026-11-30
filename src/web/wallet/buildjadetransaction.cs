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
   public class buildjadetransaction : GXProcedure
   {
      public buildjadetransaction( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public buildjadetransaction( IGxContext context )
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
         this.AV15sendAllCoins = aP0_sendAllCoins;
         this.AV17transactionFee = aP1_transactionFee;
         this.AV11networkType = aP2_networkType;
         this.AV18transactionsToSend = aP3_transactionsToSend;
         this.AV10inSendCoins = aP4_inSendCoins;
         this.AV16sendTo = aP5_sendTo;
         this.AV14returnTo = aP6_returnTo;
         this.AV19virtualSize = 0 ;
         this.AV9hexTransaction = "" ;
         this.AV8error = "" ;
         initialize();
         ExecuteImpl();
         aP7_virtualSize=this.AV19virtualSize;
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
         this.AV15sendAllCoins = aP0_sendAllCoins;
         this.AV17transactionFee = aP1_transactionFee;
         this.AV11networkType = aP2_networkType;
         this.AV18transactionsToSend = aP3_transactionsToSend;
         this.AV10inSendCoins = aP4_inSendCoins;
         this.AV16sendTo = aP5_sendTo;
         this.AV14returnTo = aP6_returnTo;
         this.AV19virtualSize = 0 ;
         this.AV9hexTransaction = "" ;
         this.AV8error = "" ;
         SubmitImpl();
         aP7_virtualSize=this.AV19virtualSize;
         aP8_hexTransaction=this.AV9hexTransaction;
         aP9_error=this.AV8error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_SdtWallet1 = AV20wallet;
         new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
         AV20wallet = GXt_SdtWallet1;
         GXt_char2 = AV8error;
         new GeneXus.Programs.wallet.planwalletpayment(context ).execute(  AV15sendAllCoins,  AV17transactionFee,  AV11networkType,  AV18transactionsToSend,  AV10inSendCoins,  AV16sendTo,  AV14returnTo, out  AV12plan, out  GXt_char2) ;
         AV8error = GXt_char2;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
         {
            cleanup();
            if (true) return;
         }
         AV22walletTypeText = AV20wallet.gxTpr_Wallettype;
         AV13result.FromJSonString(AV21walletSpend.signwithjade(StringUtil.Trim( AV20wallet.gxTpr_Jadedevice), AV12plan, AV22walletTypeText), null);
         if ( AV13result.gxTpr_Success )
         {
            AV9hexTransaction = AV13result.gxTpr_Hextransaction;
            AV19virtualSize = AV13result.gxTpr_Virtualsize;
         }
         else
         {
            AV8error = StringUtil.Trim( AV13result.gxTpr_Error);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
            {
               AV8error = "The Jade did not sign the payment";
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
         AV20wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_char2 = "";
         AV12plan = "";
         AV22walletTypeText = "";
         AV13result = new GeneXus.Programs.wallet.SdtWalletSpendResult(context);
         AV21walletSpend = new GeneXus.Programs.distributedcryptographylib.SdtWalletSpend(context);
         /* GeneXus formulas. */
      }

      private long AV19virtualSize ;
      private decimal AV17transactionFee ;
      private decimal AV10inSendCoins ;
      private string AV11networkType ;
      private string AV16sendTo ;
      private string AV14returnTo ;
      private string AV8error ;
      private string GXt_char2 ;
      private bool AV15sendAllCoins ;
      private string AV9hexTransaction ;
      private string AV12plan ;
      private string AV22walletTypeText ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> AV18transactionsToSend ;
      private GeneXus.Programs.wallet.SdtWallet AV20wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GeneXus.Programs.wallet.SdtWalletSpendResult AV13result ;
      private GeneXus.Programs.distributedcryptographylib.SdtWalletSpend AV21walletSpend ;
      private long aP7_virtualSize ;
      private string aP8_hexTransaction ;
      private string aP9_error ;
   }

}
