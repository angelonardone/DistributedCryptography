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
   public class replacewallettransaction : GXProcedure
   {
      public replacewallettransaction( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public replacewallettransaction( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_transactionId ,
                           decimal aP1_feeRate ,
                           bool aP2_cancel ,
                           bool aP3_allowDecrease ,
                           out string aP4_newTxId ,
                           out string aP5_errorTitle ,
                           out string aP6_error )
      {
         this.AV26transactionId = aP0_transactionId;
         this.AV15feeRate = aP1_feeRate;
         this.AV10cancel = aP2_cancel;
         this.AV8allowDecrease = aP3_allowDecrease;
         this.AV19newTxId = "" ;
         this.AV14errorTitle = "" ;
         this.AV13error = "" ;
         initialize();
         ExecuteImpl();
         aP4_newTxId=this.AV19newTxId;
         aP5_errorTitle=this.AV14errorTitle;
         aP6_error=this.AV13error;
      }

      public string executeUdp( string aP0_transactionId ,
                                decimal aP1_feeRate ,
                                bool aP2_cancel ,
                                bool aP3_allowDecrease ,
                                out string aP4_newTxId ,
                                out string aP5_errorTitle )
      {
         execute(aP0_transactionId, aP1_feeRate, aP2_cancel, aP3_allowDecrease, out aP4_newTxId, out aP5_errorTitle, out aP6_error);
         return AV13error ;
      }

      public void executeSubmit( string aP0_transactionId ,
                                 decimal aP1_feeRate ,
                                 bool aP2_cancel ,
                                 bool aP3_allowDecrease ,
                                 out string aP4_newTxId ,
                                 out string aP5_errorTitle ,
                                 out string aP6_error )
      {
         this.AV26transactionId = aP0_transactionId;
         this.AV15feeRate = aP1_feeRate;
         this.AV10cancel = aP2_cancel;
         this.AV8allowDecrease = aP3_allowDecrease;
         this.AV19newTxId = "" ;
         this.AV14errorTitle = "" ;
         this.AV13error = "" ;
         SubmitImpl();
         aP4_newTxId=this.AV19newTxId;
         aP5_errorTitle=this.AV14errorTitle;
         aP6_error=this.AV13error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV25transactionFileName = "transactions.trn";
         GXt_SdtWallet1 = AV27wallet;
         new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
         AV27wallet = GXt_SdtWallet1;
         new GeneXus.Programs.wallet.planwalletreplacement(context ).execute(  AV25transactionFileName,  AV26transactionId,  AV15feeRate,  AV10cancel,  AV8allowDecrease, out  AV22result, out  AV12coins, out  AV13error) ;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
         {
            new GeneXus.Programs.wallet.cleanprivatekeys(context ).execute( ) ;
            AV14errorTitle = "The payment could not be replaced: ";
            cleanup();
            if (true) return;
         }
         AV30GXV1 = 1;
         while ( AV30GXV1 <= AV22result.gxTpr_Inputs.Count )
         {
            AV20planInput = ((GeneXus.Programs.wallet.SdtWalletSpendResult_inputsItem)AV22result.gxTpr_Inputs.Item(AV30GXV1));
            AV24spentOutpoints.Add(StringUtil.Trim( AV20planInput.gxTpr_Txid)+":"+StringUtil.Trim( StringUtil.Str( (decimal)(AV20planInput.gxTpr_Vout), 10, 0)), 0);
            AV30GXV1 = (int)(AV30GXV1+1);
         }
         if ( StringUtil.StrCmp(AV27wallet.gxTpr_Keystorage, "Ruby") == 0 )
         {
            AV29walletTypeText = AV27wallet.gxTpr_Wallettype;
            AV23signResult.FromJSonString(AV28walletSpend.signwithruby(StringUtil.Trim( AV27wallet.gxTpr_Rubydevice), AV22result.gxTpr_Plan, AV29walletTypeText), null);
         }
         else
         {
            if ( StringUtil.StrCmp(AV27wallet.gxTpr_Keystorage, "Trezor") == 0 )
            {
               AV29walletTypeText = AV27wallet.gxTpr_Wallettype;
               AV23signResult.FromJSonString(AV28walletSpend.signwithtrezor(StringUtil.Trim( AV27wallet.gxTpr_Trezordevice), AV22result.gxTpr_Plan, AV29walletTypeText), null);
            }
            else
            {
               if ( StringUtil.StrCmp(AV27wallet.gxTpr_Keystorage, "Jade") == 0 )
               {
                  AV29walletTypeText = AV27wallet.gxTpr_Wallettype;
                  AV23signResult.FromJSonString(AV28walletSpend.signwithjade(StringUtil.Trim( AV27wallet.gxTpr_Jadedevice), AV22result.gxTpr_Plan, AV29walletTypeText), null);
               }
               else
               {
                  AV31GXV2 = 1;
                  while ( AV31GXV2 <= AV22result.gxTpr_Inputs.Count )
                  {
                     AV20planInput = ((GeneXus.Programs.wallet.SdtWalletSpendResult_inputsItem)AV22result.gxTpr_Inputs.Item(AV31GXV2));
                     AV32GXV3 = 1;
                     while ( AV32GXV3 <= AV12coins.Count )
                     {
                        AV11coin = ((GeneXus.Programs.wallet.SdtSDTAddressHistory)AV12coins.Item(AV32GXV3));
                        if ( ( StringUtil.StrCmp(StringUtil.Trim( AV11coin.gxTpr_Receivedtransactionid), StringUtil.Trim( AV20planInput.gxTpr_Txid)) == 0 ) && ( AV11coin.gxTpr_Recivedn == AV20planInput.gxTpr_Vout ) )
                        {
                           GXt_char2 = AV21privateKey;
                           new GeneXus.Programs.wallet.getprivatekeyfromaddresshistory(context ).execute(  AV11coin, out  GXt_char2) ;
                           AV21privateKey = GXt_char2;
                           AV16keys.Add(AV21privateKey, 0);
                           if (true) break;
                        }
                        AV32GXV3 = (int)(AV32GXV3+1);
                     }
                     AV31GXV2 = (int)(AV31GXV2+1);
                  }
                  AV21privateKey = "";
                  AV17keysJson = AV16keys.ToJSonString(false);
                  AV16keys.Clear();
                  AV23signResult.FromJSonString(AV28walletSpend.signwithkeys(AV22result.gxTpr_Plan, AV17keysJson), null);
                  AV17keysJson = "";
               }
            }
         }
         new GeneXus.Programs.wallet.cleanprivatekeys(context ).execute( ) ;
         if ( ! AV23signResult.gxTpr_Success )
         {
            AV13error = StringUtil.Trim( AV23signResult.gxTpr_Error);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
            {
               AV13error = "The replacement was not signed";
            }
            AV14errorTitle = "The payment could not be replaced: ";
            cleanup();
            if (true) return;
         }
         GXt_char2 = AV13error;
         new GeneXus.Programs.wallet.sendrawtransaction(context ).execute(  AV23signResult.gxTpr_Hextransaction, out  AV19newTxId, out  GXt_char2) ;
         AV13error = GXt_char2;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
         {
            AV14errorTitle = "The network did not accept the replacement: ";
            cleanup();
            if (true) return;
         }
         if ( AV10cancel )
         {
            AV18kind = "cancel";
         }
         else
         {
            AV18kind = "bump";
         }
         GXt_char2 = AV13error;
         new GeneXus.Programs.wallet.recordreplacement(context ).execute(  AV25transactionFileName,  AV26transactionId,  AV19newTxId,  AV24spentOutpoints, out  GXt_char2) ;
         AV13error = GXt_char2;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
         {
            GXt_char2 = AV13error;
            new GeneXus.Programs.wallet.recordsentoutputs(context ).execute(  AV25transactionFileName,  AV19newTxId,  AV23signResult.gxTpr_Hextransaction, out  GXt_char2) ;
            AV13error = GXt_char2;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
         {
            GXt_char2 = AV13error;
            new GeneXus.Programs.wallet.savesenttransaction(context ).execute(  AV25transactionFileName,  AV19newTxId,  AV23signResult.gxTpr_Hextransaction,  AV18kind,  AV26transactionId, out  GXt_char2) ;
            AV13error = GXt_char2;
         }
         new GeneXus.Programs.sudodb.removetransaction(context ).execute(  AV26transactionId, out  AV9auxError) ;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
         {
            AV14errorTitle = "The replacement was sent, but the wallet could not record it: ";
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
         AV19newTxId = "";
         AV14errorTitle = "";
         AV13error = "";
         AV25transactionFileName = "";
         AV27wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV22result = new GeneXus.Programs.wallet.SdtWalletSpendResult(context);
         AV12coins = new GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory>( context, "SDTAddressHistory", "distributedcryptography");
         AV20planInput = new GeneXus.Programs.wallet.SdtWalletSpendResult_inputsItem(context);
         AV24spentOutpoints = new GxSimpleCollection<string>();
         AV29walletTypeText = "";
         AV23signResult = new GeneXus.Programs.wallet.SdtWalletSpendResult(context);
         AV28walletSpend = new GeneXus.Programs.distributedcryptographylib.SdtWalletSpend(context);
         AV11coin = new GeneXus.Programs.wallet.SdtSDTAddressHistory(context);
         AV21privateKey = "";
         AV16keys = new GxSimpleCollection<string>();
         AV17keysJson = "";
         AV18kind = "";
         GXt_char2 = "";
         AV9auxError = "";
         /* GeneXus formulas. */
      }

      private int AV30GXV1 ;
      private int AV31GXV2 ;
      private int AV32GXV3 ;
      private decimal AV15feeRate ;
      private string AV26transactionId ;
      private string AV19newTxId ;
      private string AV14errorTitle ;
      private string AV13error ;
      private string AV25transactionFileName ;
      private string AV21privateKey ;
      private string AV18kind ;
      private string GXt_char2 ;
      private string AV9auxError ;
      private bool AV10cancel ;
      private bool AV8allowDecrease ;
      private string AV17keysJson ;
      private string AV29walletTypeText ;
      private GeneXus.Programs.wallet.SdtWallet AV27wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GeneXus.Programs.wallet.SdtWalletSpendResult AV22result ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> AV12coins ;
      private GeneXus.Programs.wallet.SdtWalletSpendResult_inputsItem AV20planInput ;
      private GxSimpleCollection<string> AV24spentOutpoints ;
      private GeneXus.Programs.wallet.SdtWalletSpendResult AV23signResult ;
      private GeneXus.Programs.distributedcryptographylib.SdtWalletSpend AV28walletSpend ;
      private GeneXus.Programs.wallet.SdtSDTAddressHistory AV11coin ;
      private GxSimpleCollection<string> AV16keys ;
      private string aP4_newTxId ;
      private string aP5_errorTitle ;
      private string aP6_error ;
   }

}
