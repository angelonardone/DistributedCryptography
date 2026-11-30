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
   public class buildtransaction : GXProcedure
   {
      public buildtransaction( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public buildtransaction( IGxContext context )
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
         this.AV28sendAllCoins = aP0_sendAllCoins;
         this.AV12transactionFee = aP1_transactionFee;
         this.AV10networkType = aP2_networkType;
         this.AV13transactionsToSend = aP3_transactionsToSend;
         this.AV29inSendCoins = aP4_inSendCoins;
         this.AV21sendTo = aP5_sendTo;
         this.AV23returnTo = aP6_returnTo;
         this.AV14virtualSize = 0 ;
         this.AV9hexTransaction = "" ;
         this.AV8error = "" ;
         initialize();
         ExecuteImpl();
         aP7_virtualSize=this.AV14virtualSize;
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
         this.AV28sendAllCoins = aP0_sendAllCoins;
         this.AV12transactionFee = aP1_transactionFee;
         this.AV10networkType = aP2_networkType;
         this.AV13transactionsToSend = aP3_transactionsToSend;
         this.AV29inSendCoins = aP4_inSendCoins;
         this.AV21sendTo = aP5_sendTo;
         this.AV23returnTo = aP6_returnTo;
         this.AV14virtualSize = 0 ;
         this.AV9hexTransaction = "" ;
         this.AV8error = "" ;
         SubmitImpl();
         aP7_virtualSize=this.AV14virtualSize;
         aP8_hexTransaction=this.AV9hexTransaction;
         aP9_error=this.AV8error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_char1 = AV8error;
         new GeneXus.Programs.wallet.planwalletpayment(context ).execute(  AV28sendAllCoins,  AV12transactionFee,  AV10networkType,  AV13transactionsToSend,  AV29inSendCoins,  AV21sendTo,  AV23returnTo, out  AV32plan, out  GXt_char1) ;
         AV8error = GXt_char1;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
         {
            cleanup();
            if (true) return;
         }
         AV35GXV1 = 1;
         while ( AV35GXV1 <= AV13transactionsToSend.Count )
         {
            AV15oneAddressHistory = ((GeneXus.Programs.wallet.SdtSDTAddressHistory)AV13transactionsToSend.Item(AV35GXV1));
            GXt_char1 = AV20privateKey;
            new GeneXus.Programs.wallet.getprivatekeyfromaddresshistory(context ).execute(  AV15oneAddressHistory, out  GXt_char1) ;
            AV20privateKey = GXt_char1;
            AV30keys.Add(AV20privateKey, 0);
            AV35GXV1 = (int)(AV35GXV1+1);
         }
         AV20privateKey = "";
         AV31keysJson = AV30keys.ToJSonString(false);
         AV30keys.Clear();
         AV33result.FromJSonString(AV34walletSpend.signwithkeys(AV32plan, AV31keysJson), null);
         AV31keysJson = "";
         if ( AV33result.gxTpr_Success )
         {
            AV9hexTransaction = AV33result.gxTpr_Hextransaction;
            AV14virtualSize = AV33result.gxTpr_Virtualsize;
         }
         else
         {
            AV8error = StringUtil.Trim( AV33result.gxTpr_Error);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
            {
               AV8error = "The payment could not be signed";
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
         AV32plan = "";
         AV15oneAddressHistory = new GeneXus.Programs.wallet.SdtSDTAddressHistory(context);
         AV20privateKey = "";
         GXt_char1 = "";
         AV30keys = new GxSimpleCollection<string>();
         AV31keysJson = "";
         AV33result = new GeneXus.Programs.wallet.SdtWalletSpendResult(context);
         AV34walletSpend = new GeneXus.Programs.distributedcryptographylib.SdtWalletSpend(context);
         /* GeneXus formulas. */
      }

      private int AV35GXV1 ;
      private long AV14virtualSize ;
      private decimal AV12transactionFee ;
      private decimal AV29inSendCoins ;
      private string AV10networkType ;
      private string AV21sendTo ;
      private string AV23returnTo ;
      private string AV8error ;
      private string AV20privateKey ;
      private string GXt_char1 ;
      private bool AV28sendAllCoins ;
      private string AV9hexTransaction ;
      private string AV32plan ;
      private string AV31keysJson ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> AV13transactionsToSend ;
      private GeneXus.Programs.wallet.SdtSDTAddressHistory AV15oneAddressHistory ;
      private GxSimpleCollection<string> AV30keys ;
      private GeneXus.Programs.wallet.SdtWalletSpendResult AV33result ;
      private GeneXus.Programs.distributedcryptographylib.SdtWalletSpend AV34walletSpend ;
      private long aP7_virtualSize ;
      private string aP8_hexTransaction ;
      private string aP9_error ;
   }

}
