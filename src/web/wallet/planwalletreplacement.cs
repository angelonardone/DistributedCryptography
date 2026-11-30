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
   public class planwalletreplacement : GXProcedure
   {
      public planwalletreplacement( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public planwalletreplacement( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_transactionFileName ,
                           string aP1_transactionId ,
                           decimal aP2_feeRate ,
                           bool aP3_cancel ,
                           bool aP4_allowDecrease ,
                           out GeneXus.Programs.wallet.SdtWalletSpendResult aP5_result ,
                           out GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP6_coins ,
                           out string aP7_error )
      {
         this.AV35transactionFileName = aP0_transactionFileName;
         this.AV36transactionId = aP1_transactionId;
         this.AV22feeRate = aP2_feeRate;
         this.AV11cancel = aP3_cancel;
         this.AV9allowDecrease = aP4_allowDecrease;
         this.AV33result = new GeneXus.Programs.wallet.SdtWalletSpendResult(context) ;
         this.AV17coins = new GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory>( context, "SDTAddressHistory", "distributedcryptography") ;
         this.AV19error = "" ;
         initialize();
         ExecuteImpl();
         aP5_result=this.AV33result;
         aP6_coins=this.AV17coins;
         aP7_error=this.AV19error;
      }

      public string executeUdp( string aP0_transactionFileName ,
                                string aP1_transactionId ,
                                decimal aP2_feeRate ,
                                bool aP3_cancel ,
                                bool aP4_allowDecrease ,
                                out GeneXus.Programs.wallet.SdtWalletSpendResult aP5_result ,
                                out GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP6_coins )
      {
         execute(aP0_transactionFileName, aP1_transactionId, aP2_feeRate, aP3_cancel, aP4_allowDecrease, out aP5_result, out aP6_coins, out aP7_error);
         return AV19error ;
      }

      public void executeSubmit( string aP0_transactionFileName ,
                                 string aP1_transactionId ,
                                 decimal aP2_feeRate ,
                                 bool aP3_cancel ,
                                 bool aP4_allowDecrease ,
                                 out GeneXus.Programs.wallet.SdtWalletSpendResult aP5_result ,
                                 out GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP6_coins ,
                                 out string aP7_error )
      {
         this.AV35transactionFileName = aP0_transactionFileName;
         this.AV36transactionId = aP1_transactionId;
         this.AV22feeRate = aP2_feeRate;
         this.AV11cancel = aP3_cancel;
         this.AV9allowDecrease = aP4_allowDecrease;
         this.AV33result = new GeneXus.Programs.wallet.SdtWalletSpendResult(context) ;
         this.AV17coins = new GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory>( context, "SDTAddressHistory", "distributedcryptography") ;
         this.AV19error = "" ;
         SubmitImpl();
         aP5_result=this.AV33result;
         aP6_coins=this.AV17coins;
         aP7_error=this.AV19error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_SdtWalletInfo1 = AV38walletInfo;
         new GeneXus.Programs.wallet.getwalletinfo(context ).execute( out  GXt_SdtWalletInfo1) ;
         AV38walletInfo = GXt_SdtWalletInfo1;
         new GeneXus.Programs.wallet.getanytransactionhex(context ).execute(  AV35transactionFileName,  AV36transactionId, out  AV29originalHex, out  AV19error) ;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV19error)) )
         {
            cleanup();
            if (true) return;
         }
         AV34StoredTransactions.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  AV35transactionFileName, out  AV19error), null);
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV19error)) )
         {
            cleanup();
            if (true) return;
         }
         AV17coins = new GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory>( context, "SDTAddressHistory", "distributedcryptography");
         AV25inputs = new GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput>( context, "RubyInput", "distributedcryptography");
         AV43GXV1 = 1;
         while ( AV43GXV1 <= AV34StoredTransactions.gxTpr_Transaction.Count )
         {
            AV37TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV34StoredTransactions.gxTpr_Transaction.Item(AV43GXV1));
            if ( StringUtil.StrCmp(StringUtil.Trim( AV37TransactionItem.gxTpr_Usedin.gxTpr_Transactionid), StringUtil.Trim( AV36transactionId)) == 0 )
            {
               AV16coin = new GeneXus.Programs.wallet.SdtSDTAddressHistory(context);
               AV16coin.gxTpr_Receivedtransactionid = AV37TransactionItem.gxTpr_Transactionid;
               AV16coin.gxTpr_Recivedn = AV37TransactionItem.gxTpr_N;
               AV16coin.gxTpr_Receivedamount = AV37TransactionItem.gxTpr_Value;
               AV16coin.gxTpr_Receivedaddress = AV37TransactionItem.gxTpr_Scriptpubkey_address;
               AV16coin.gxTpr_Addressgeneratedtype = AV37TransactionItem.gxTpr_Addressgeneratedtype;
               AV16coin.gxTpr_Addresscreationsequence = AV37TransactionItem.gxTpr_Addresscreationsequence;
               AV16coin.gxTpr_Description = AV37TransactionItem.gxTpr_Description;
               new GeneXus.Programs.wallet.getanytransactionhex(context ).execute(  AV35transactionFileName,  AV37TransactionItem.gxTpr_Transactionid, out  AV23hex, out  AV19error) ;
               if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV19error)) )
               {
                  cleanup();
                  if (true) return;
               }
               AV16coin.gxTpr_Receivedtransactionhex = AV23hex;
               AV17coins.Add(AV16coin, 0);
            }
            AV43GXV1 = (int)(AV43GXV1+1);
         }
         if ( AV17coins.Count == 0 )
         {
            AV19error = "No coin of this wallet is spent by that payment";
            cleanup();
            if (true) return;
         }
         GXt_objcol_SdtRubyInput2 = AV25inputs;
         new GeneXus.Programs.wallet.walletspendinputsof(context ).execute(  AV17coins, out  GXt_objcol_SdtRubyInput2) ;
         AV25inputs = GXt_objcol_SdtRubyInput2;
         AV18describe.FromJSonString(AV39walletSpend.describe(AV29originalHex, "", AV38walletInfo.gxTpr_Networktype), null);
         if ( ! AV18describe.gxTpr_Success )
         {
            AV19error = StringUtil.Trim( AV18describe.gxTpr_Error);
            cleanup();
            if (true) return;
         }
         AV12changeAddress = "";
         AV13changeChain = -1;
         AV14changeIndex = -1;
         AV44GXV2 = 1;
         while ( AV44GXV2 <= AV18describe.gxTpr_Outputs.Count )
         {
            AV28oneOutput = ((GeneXus.Programs.wallet.SdtWalletSpendResult_outputsItem)AV18describe.gxTpr_Outputs.Item(AV44GXV2));
            if ( ( StringUtil.StrCmp(StringUtil.Trim( AV28oneOutput.gxTpr_Kind), "payment") == 0 ) && ! String.IsNullOrEmpty(StringUtil.RTrim( AV28oneOutput.gxTpr_Address)) )
            {
               new GeneXus.Programs.wallet.findchangeaddress(context ).execute(  AV35transactionFileName,  AV28oneOutput.gxTpr_Address, out  AV42isChange, out  AV41oneChain, out  AV40oneIndex) ;
               if ( AV42isChange )
               {
                  AV15changeOutputs.Add(AV28oneOutput.gxTpr_N, 0);
                  if ( String.IsNullOrEmpty(StringUtil.RTrim( AV12changeAddress)) )
                  {
                     AV12changeAddress = StringUtil.Trim( AV28oneOutput.gxTpr_Address);
                     AV13changeChain = AV41oneChain;
                     AV14changeIndex = AV40oneIndex;
                  }
               }
            }
            AV44GXV2 = (int)(AV44GXV2+1);
         }
         AV21extraInputs = new GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput>( context, "RubyInput", "distributedcryptography");
         if ( ! AV11cancel )
         {
            GXt_objcol_SdtSDTAddressHistory3 = AV24history;
            new GeneXus.Programs.wallet.gethistorywithbalance(context ).execute( out  GXt_objcol_SdtSDTAddressHistory3) ;
            AV24history = GXt_objcol_SdtSDTAddressHistory3;
            AV24history.Sort("[Balance]");
            AV8added = 0;
            AV45GXV3 = 1;
            while ( AV45GXV3 <= AV24history.Count )
            {
               AV27oneAddressHistory = ((GeneXus.Programs.wallet.SdtSDTAddressHistory)AV24history.Item(AV45GXV3));
               if ( ( AV8added < 5 ) && ( AV27oneAddressHistory.gxTpr_Balance > Convert.ToDecimal( 0 )) && ( AV27oneAddressHistory.gxTpr_Confirmations >= 1 ) && ( StringUtil.StrCmp(StringUtil.Trim( AV27oneAddressHistory.gxTpr_Receivedtransactionid), StringUtil.Trim( AV36transactionId)) != 0 ) )
               {
                  new GeneXus.Programs.wallet.getanytransactionhex(context ).execute(  AV35transactionFileName,  AV27oneAddressHistory.gxTpr_Receivedtransactionid, out  AV23hex, out  AV10auxError) ;
                  if ( String.IsNullOrEmpty(StringUtil.RTrim( AV10auxError)) )
                  {
                     AV27oneAddressHistory.gxTpr_Receivedtransactionhex = AV23hex;
                     AV17coins.Add(AV27oneAddressHistory, 0);
                     AV20extraCoins.Add(AV27oneAddressHistory, 0);
                     AV8added = (short)(AV8added+1);
                  }
               }
               AV45GXV3 = (int)(AV45GXV3+1);
            }
            GXt_objcol_SdtRubyInput2 = AV21extraInputs;
            new GeneXus.Programs.wallet.walletspendinputsof(context ).execute(  AV20extraCoins, out  GXt_objcol_SdtRubyInput2) ;
            AV21extraInputs = GXt_objcol_SdtRubyInput2;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV12changeAddress)) && ( AV11cancel || ( AV21extraInputs.Count > 0 ) ) )
         {
            GXt_char4 = AV12changeAddress;
            new GeneXus.Programs.wallet.pulloneaddress(context ).execute(  (short)(Math.Round(NumberUtil.Val( "1", "."), 18, MidpointRounding.ToEven)), out  GXt_char4) ;
            AV12changeAddress = GXt_char4;
            GXt_SdtSDT_Addressess_SDT_AddressessItem5 = AV26one_sdt_address;
            new GeneXus.Programs.wallet.searchinalladdress(context ).execute(  AV12changeAddress, out  GXt_SdtSDT_Addressess_SDT_AddressessItem5) ;
            AV26one_sdt_address = GXt_SdtSDT_Addressess_SDT_AddressessItem5;
            if ( StringUtil.StrCmp(StringUtil.Trim( AV26one_sdt_address.gxTpr_Address), StringUtil.Trim( AV12changeAddress)) == 0 )
            {
               AV13changeChain = AV26one_sdt_address.gxTpr_Generatedtype;
               AV14changeIndex = AV26one_sdt_address.gxTpr_Creationsequence;
            }
         }
         AV31request = new GeneXus.Programs.wallet.SdtWalletSpendRequest(context);
         AV31request.gxTpr_Network = AV38walletInfo.gxTpr_Networktype;
         AV31request.gxTpr_Originaltxhex = AV29originalHex;
         AV31request.gxTpr_Feeratesatvb = AV22feeRate;
         AV31request.gxTpr_Cancel = AV11cancel;
         AV31request.gxTpr_Canceladdress = AV12changeAddress;
         AV31request.gxTpr_Cancelchain = AV13changeChain;
         AV31request.gxTpr_Cancelindex = AV14changeIndex;
         AV31request.gxTpr_Changeaddress = AV12changeAddress;
         AV31request.gxTpr_Changechain = AV13changeChain;
         AV31request.gxTpr_Changeindex = AV14changeIndex;
         AV31request.gxTpr_Allowdecreasepayment = AV9allowDecrease;
         GXt_char4 = AV32requestJson;
         new GeneXus.Programs.wallet.walletspendjson(context ).execute(  AV31request,  AV25inputs,  AV30recipients,  AV21extraInputs,  AV15changeOutputs, out  GXt_char4) ;
         AV32requestJson = GXt_char4;
         AV33result.FromJSonString(AV39walletSpend.planreplacement(AV32requestJson), null);
         if ( ! AV33result.gxTpr_Success )
         {
            AV19error = StringUtil.Trim( AV33result.gxTpr_Error);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV19error)) )
            {
               AV19error = "The replacement could not be built";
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
         AV33result = new GeneXus.Programs.wallet.SdtWalletSpendResult(context);
         AV17coins = new GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory>( context, "SDTAddressHistory", "distributedcryptography");
         AV19error = "";
         AV38walletInfo = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         GXt_SdtWalletInfo1 = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         AV29originalHex = "";
         AV34StoredTransactions = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
         AV25inputs = new GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput>( context, "RubyInput", "distributedcryptography");
         AV37TransactionItem = new GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem(context);
         AV16coin = new GeneXus.Programs.wallet.SdtSDTAddressHistory(context);
         AV23hex = "";
         AV18describe = new GeneXus.Programs.wallet.SdtWalletSpendResult(context);
         AV39walletSpend = new GeneXus.Programs.distributedcryptographylib.SdtWalletSpend(context);
         AV12changeAddress = "";
         AV28oneOutput = new GeneXus.Programs.wallet.SdtWalletSpendResult_outputsItem(context);
         AV15changeOutputs = new GxSimpleCollection<long>();
         AV21extraInputs = new GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput>( context, "RubyInput", "distributedcryptography");
         AV24history = new GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory>( context, "SDTAddressHistory", "distributedcryptography");
         GXt_objcol_SdtSDTAddressHistory3 = new GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory>( context, "SDTAddressHistory", "distributedcryptography");
         AV27oneAddressHistory = new GeneXus.Programs.wallet.SdtSDTAddressHistory(context);
         AV10auxError = "";
         AV20extraCoins = new GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory>( context, "SDTAddressHistory", "distributedcryptography");
         GXt_objcol_SdtRubyInput2 = new GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput>( context, "RubyInput", "distributedcryptography");
         AV26one_sdt_address = new GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem(context);
         GXt_SdtSDT_Addressess_SDT_AddressessItem5 = new GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem(context);
         AV31request = new GeneXus.Programs.wallet.SdtWalletSpendRequest(context);
         AV32requestJson = "";
         GXt_char4 = "";
         AV30recipients = new GXBaseCollection<GeneXus.Programs.wallet.SdtWalletSpendRecipient>( context, "WalletSpendRecipient", "distributedcryptography");
         /* GeneXus formulas. */
      }

      private short AV8added ;
      private int AV43GXV1 ;
      private int AV44GXV2 ;
      private int AV45GXV3 ;
      private long AV13changeChain ;
      private long AV14changeIndex ;
      private long AV41oneChain ;
      private long AV40oneIndex ;
      private decimal AV22feeRate ;
      private string AV35transactionFileName ;
      private string AV36transactionId ;
      private string AV19error ;
      private string AV12changeAddress ;
      private string AV10auxError ;
      private string GXt_char4 ;
      private bool AV11cancel ;
      private bool AV9allowDecrease ;
      private bool AV42isChange ;
      private string AV29originalHex ;
      private string AV23hex ;
      private string AV32requestJson ;
      private GeneXus.Programs.wallet.SdtWalletSpendResult AV33result ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> AV17coins ;
      private GeneXus.Programs.wallet.SdtWalletInfo AV38walletInfo ;
      private GeneXus.Programs.wallet.SdtWalletInfo GXt_SdtWalletInfo1 ;
      private GeneXus.Programs.wallet.SdtStoredTransactions AV34StoredTransactions ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> AV25inputs ;
      private GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem AV37TransactionItem ;
      private GeneXus.Programs.wallet.SdtSDTAddressHistory AV16coin ;
      private GeneXus.Programs.wallet.SdtWalletSpendResult AV18describe ;
      private GeneXus.Programs.distributedcryptographylib.SdtWalletSpend AV39walletSpend ;
      private GeneXus.Programs.wallet.SdtWalletSpendResult_outputsItem AV28oneOutput ;
      private GxSimpleCollection<long> AV15changeOutputs ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> AV21extraInputs ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> AV24history ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> GXt_objcol_SdtSDTAddressHistory3 ;
      private GeneXus.Programs.wallet.SdtSDTAddressHistory AV27oneAddressHistory ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> AV20extraCoins ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> GXt_objcol_SdtRubyInput2 ;
      private GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem AV26one_sdt_address ;
      private GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem GXt_SdtSDT_Addressess_SDT_AddressessItem5 ;
      private GeneXus.Programs.wallet.SdtWalletSpendRequest AV31request ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtWalletSpendRecipient> AV30recipients ;
      private GeneXus.Programs.wallet.SdtWalletSpendResult aP5_result ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP6_coins ;
      private string aP7_error ;
   }

}
