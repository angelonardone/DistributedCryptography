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
   public class planwalletpayment : GXProcedure
   {
      public planwalletpayment( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public planwalletpayment( IGxContext context )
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
                           out string aP7_plan ,
                           out string aP8_error )
      {
         this.AV22sendAllCoins = aP0_sendAllCoins;
         this.AV24transactionFee = aP1_transactionFee;
         this.AV13networkType = aP2_networkType;
         this.AV25transactionsToSend = aP3_transactionsToSend;
         this.AV12inSendCoins = aP4_inSendCoins;
         this.AV23sendTo = aP5_sendTo;
         this.AV21returnTo = aP6_returnTo;
         this.AV15plan = "" ;
         this.AV9error = "" ;
         initialize();
         ExecuteImpl();
         aP7_plan=this.AV15plan;
         aP8_error=this.AV9error;
      }

      public string executeUdp( bool aP0_sendAllCoins ,
                                decimal aP1_transactionFee ,
                                string aP2_networkType ,
                                GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP3_transactionsToSend ,
                                decimal aP4_inSendCoins ,
                                string aP5_sendTo ,
                                string aP6_returnTo ,
                                out string aP7_plan )
      {
         execute(aP0_sendAllCoins, aP1_transactionFee, aP2_networkType, aP3_transactionsToSend, aP4_inSendCoins, aP5_sendTo, aP6_returnTo, out aP7_plan, out aP8_error);
         return AV9error ;
      }

      public void executeSubmit( bool aP0_sendAllCoins ,
                                 decimal aP1_transactionFee ,
                                 string aP2_networkType ,
                                 GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP3_transactionsToSend ,
                                 decimal aP4_inSendCoins ,
                                 string aP5_sendTo ,
                                 string aP6_returnTo ,
                                 out string aP7_plan ,
                                 out string aP8_error )
      {
         this.AV22sendAllCoins = aP0_sendAllCoins;
         this.AV24transactionFee = aP1_transactionFee;
         this.AV13networkType = aP2_networkType;
         this.AV25transactionsToSend = aP3_transactionsToSend;
         this.AV12inSendCoins = aP4_inSendCoins;
         this.AV23sendTo = aP5_sendTo;
         this.AV21returnTo = aP6_returnTo;
         this.AV15plan = "" ;
         this.AV9error = "" ;
         SubmitImpl();
         aP7_plan=this.AV15plan;
         aP8_error=this.AV9error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV18request = new GeneXus.Programs.wallet.SdtWalletSpendRequest(context);
         AV18request.gxTpr_Network = AV13networkType;
         AV18request.gxTpr_Sendall = AV22sendAllCoins;
         AV18request.gxTpr_Feebtc = AV24transactionFee;
         AV18request.gxTpr_Changechain = -1;
         AV18request.gxTpr_Changeindex = -1;
         AV18request.gxTpr_Cancelchain = -1;
         AV18request.gxTpr_Cancelindex = -1;
         if ( ! AV22sendAllCoins )
         {
            AV18request.gxTpr_Changeaddress = AV21returnTo;
            GXt_SdtSDT_Addressess_SDT_AddressessItem1 = AV14one_sdt_address;
            new GeneXus.Programs.wallet.searchinalladdress(context ).execute(  AV21returnTo, out  GXt_SdtSDT_Addressess_SDT_AddressessItem1) ;
            AV14one_sdt_address = GXt_SdtSDT_Addressess_SDT_AddressessItem1;
            if ( StringUtil.StrCmp(StringUtil.Trim( AV14one_sdt_address.gxTpr_Address), StringUtil.Trim( AV21returnTo)) == 0 )
            {
               AV18request.gxTpr_Changechain = AV14one_sdt_address.gxTpr_Generatedtype;
               AV18request.gxTpr_Changeindex = AV14one_sdt_address.gxTpr_Creationsequence;
            }
         }
         AV16recipient = new GeneXus.Programs.wallet.SdtWalletSpendRecipient(context);
         AV16recipient.gxTpr_Address = AV23sendTo;
         AV16recipient.gxTpr_Amountbtc = AV12inSendCoins;
         AV17recipients.Add(AV16recipient, 0);
         GXt_objcol_SdtRubyInput2 = AV11inputs;
         new GeneXus.Programs.wallet.walletspendinputsof(context ).execute(  AV25transactionsToSend, out  GXt_objcol_SdtRubyInput2) ;
         AV11inputs = GXt_objcol_SdtRubyInput2;
         GXt_char3 = AV19requestJson;
         new GeneXus.Programs.wallet.walletspendjson(context ).execute(  AV18request,  AV11inputs,  AV17recipients,  AV10extraInputs,  AV8changeOutputs, out  GXt_char3) ;
         AV19requestJson = GXt_char3;
         AV20result.FromJSonString(AV26walletSpend.planpayment(AV19requestJson), null);
         if ( AV20result.gxTpr_Success )
         {
            AV15plan = AV20result.gxTpr_Plan;
         }
         else
         {
            AV9error = StringUtil.Trim( AV20result.gxTpr_Error);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV9error)) )
            {
               AV9error = "The payment could not be built";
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
         AV15plan = "";
         AV9error = "";
         AV18request = new GeneXus.Programs.wallet.SdtWalletSpendRequest(context);
         AV14one_sdt_address = new GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem(context);
         GXt_SdtSDT_Addressess_SDT_AddressessItem1 = new GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem(context);
         AV16recipient = new GeneXus.Programs.wallet.SdtWalletSpendRecipient(context);
         AV17recipients = new GXBaseCollection<GeneXus.Programs.wallet.SdtWalletSpendRecipient>( context, "WalletSpendRecipient", "distributedcryptography");
         AV11inputs = new GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput>( context, "RubyInput", "distributedcryptography");
         GXt_objcol_SdtRubyInput2 = new GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput>( context, "RubyInput", "distributedcryptography");
         AV19requestJson = "";
         GXt_char3 = "";
         AV10extraInputs = new GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput>( context, "RubyInput", "distributedcryptography");
         AV8changeOutputs = new GxSimpleCollection<long>();
         AV20result = new GeneXus.Programs.wallet.SdtWalletSpendResult(context);
         AV26walletSpend = new GeneXus.Programs.distributedcryptographylib.SdtWalletSpend(context);
         /* GeneXus formulas. */
      }

      private decimal AV24transactionFee ;
      private decimal AV12inSendCoins ;
      private string AV13networkType ;
      private string AV23sendTo ;
      private string AV21returnTo ;
      private string AV9error ;
      private string GXt_char3 ;
      private bool AV22sendAllCoins ;
      private string AV15plan ;
      private string AV19requestJson ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> AV25transactionsToSend ;
      private GeneXus.Programs.wallet.SdtWalletSpendRequest AV18request ;
      private GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem AV14one_sdt_address ;
      private GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem GXt_SdtSDT_Addressess_SDT_AddressessItem1 ;
      private GeneXus.Programs.wallet.SdtWalletSpendRecipient AV16recipient ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtWalletSpendRecipient> AV17recipients ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> AV11inputs ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> GXt_objcol_SdtRubyInput2 ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> AV10extraInputs ;
      private GxSimpleCollection<long> AV8changeOutputs ;
      private GeneXus.Programs.wallet.SdtWalletSpendResult AV20result ;
      private GeneXus.Programs.distributedcryptographylib.SdtWalletSpend AV26walletSpend ;
      private string aP7_plan ;
      private string aP8_error ;
   }

}
