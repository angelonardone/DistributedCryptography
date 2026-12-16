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
   public class buildtransactiontimevaultsegwit : GXProcedure
   {
      public buildtransactiontimevaultsegwit( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public buildtransactiontimevaultsegwit( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( GeneXus.Programs.wallet.registered.SdtGroup_SDT aP0_group_sdt ,
                           bool aP1_estimateOnly ,
                           decimal aP2_transactionFee ,
                           string aP3_networkType ,
                           decimal aP4_inSendCoins ,
                           string aP5_sendTo ,
                           ref GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP6_transactionsToSend ,
                           out long aP7_virtualSize ,
                           out string aP8_hexTransaction ,
                           out bool aP9_verified ,
                           out string aP10_error )
      {
         this.AV15group_sdt = aP0_group_sdt;
         this.AV11estimateOnly = aP1_estimateOnly;
         this.AV31transactionFee = aP2_transactionFee;
         this.AV22networkType = aP3_networkType;
         this.AV17inSendCoins = aP4_inSendCoins;
         this.AV27sendTo = aP5_sendTo;
         this.AV32transactionsToSend = aP6_transactionsToSend;
         this.AV34virtualSize = 0 ;
         this.AV16hexTransaction = "" ;
         this.AV33verified = false ;
         this.AV10error = "" ;
         initialize();
         ExecuteImpl();
         aP6_transactionsToSend=this.AV32transactionsToSend;
         aP7_virtualSize=this.AV34virtualSize;
         aP8_hexTransaction=this.AV16hexTransaction;
         aP9_verified=this.AV33verified;
         aP10_error=this.AV10error;
      }

      public string executeUdp( GeneXus.Programs.wallet.registered.SdtGroup_SDT aP0_group_sdt ,
                                bool aP1_estimateOnly ,
                                decimal aP2_transactionFee ,
                                string aP3_networkType ,
                                decimal aP4_inSendCoins ,
                                string aP5_sendTo ,
                                ref GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP6_transactionsToSend ,
                                out long aP7_virtualSize ,
                                out string aP8_hexTransaction ,
                                out bool aP9_verified )
      {
         execute(aP0_group_sdt, aP1_estimateOnly, aP2_transactionFee, aP3_networkType, aP4_inSendCoins, aP5_sendTo, ref aP6_transactionsToSend, out aP7_virtualSize, out aP8_hexTransaction, out aP9_verified, out aP10_error);
         return AV10error ;
      }

      public void executeSubmit( GeneXus.Programs.wallet.registered.SdtGroup_SDT aP0_group_sdt ,
                                 bool aP1_estimateOnly ,
                                 decimal aP2_transactionFee ,
                                 string aP3_networkType ,
                                 decimal aP4_inSendCoins ,
                                 string aP5_sendTo ,
                                 ref GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP6_transactionsToSend ,
                                 out long aP7_virtualSize ,
                                 out string aP8_hexTransaction ,
                                 out bool aP9_verified ,
                                 out string aP10_error )
      {
         this.AV15group_sdt = aP0_group_sdt;
         this.AV11estimateOnly = aP1_estimateOnly;
         this.AV31transactionFee = aP2_transactionFee;
         this.AV22networkType = aP3_networkType;
         this.AV17inSendCoins = aP4_inSendCoins;
         this.AV27sendTo = aP5_sendTo;
         this.AV32transactionsToSend = aP6_transactionsToSend;
         this.AV34virtualSize = 0 ;
         this.AV16hexTransaction = "" ;
         this.AV33verified = false ;
         this.AV10error = "" ;
         SubmitImpl();
         aP6_transactionsToSend=this.AV32transactionsToSend;
         aP7_virtualSize=this.AV34virtualSize;
         aP8_hexTransaction=this.AV16hexTransaction;
         aP9_verified=this.AV33verified;
         aP10_error=this.AV10error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_SdtWalletInfo1 = AV35walletInfo;
         new GeneXus.Programs.wallet.getwalletinfo(context ).execute( out  GXt_SdtWalletInfo1) ;
         AV35walletInfo = GXt_SdtWalletInfo1;
         if ( ( StringUtil.StrCmp(AV35walletInfo.gxTpr_Keystorage, "Trezor") == 0 ) || ( StringUtil.StrCmp(AV35walletInfo.gxTpr_Keystorage, "Jade") == 0 ) )
         {
            AV10error = "A Time Encrypted Vault can not be signed on a Trezor or a Jade yet: use a software wallet or Ruby";
            cleanup();
            if (true) return;
         }
         AV37onRuby = false;
         if ( StringUtil.StrCmp(AV35walletInfo.gxTpr_Keystorage, "Ruby") == 0 )
         {
            AV37onRuby = true;
         }
         GXt_SdtWallet2 = AV38wallet;
         new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet2) ;
         AV38wallet = GXt_SdtWallet2;
         GXt_SdtExternalUser3 = AV12externalUser;
         new GeneXus.Programs.distcrypt.getexternaluser(context ).execute( out  GXt_SdtExternalUser3) ;
         AV12externalUser = GXt_SdtExternalUser3;
         if ( ! AV15group_sdt.gxTpr_Amigroupowner )
         {
            GXt_char4 = AV10error;
            new GeneXus.Programs.distributedcryptographylib.decryptjsonfor(context ).execute(  AV15group_sdt.gxTpr_Encryptedtextshare,  AV15group_sdt.gxTpr_Encpassword,  AV12externalUser.gxTpr_Groupskeyinfo.gxTpr_Privatekey, out  AV26secret, out  GXt_char4) ;
            AV10error = GXt_char4;
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV10error)) )
            {
               cleanup();
               if (true) return;
            }
         }
         AV19inputs = new GXBaseCollection<GeneXus.Programs.wallet.registered.SdtTimeVaultSpendInputs_TimeVaultSpendInput>( context, "TimeVaultSpendInput", "distributedcryptography");
         AV39GXV1 = 1;
         while ( AV39GXV1 <= AV32transactionsToSend.Count )
         {
            AV23oneAddressHistory = ((GeneXus.Programs.wallet.SdtSDTAddressHistory)AV32transactionsToSend.Item(AV39GXV1));
            AV28sequence = AV23oneAddressHistory.gxTpr_Addresscreationsequence;
            if ( (Convert.ToDecimal( AV23oneAddressHistory.gxTpr_Addressgeneratedtype ) != NumberUtil.Val( "4", ".") ) )
            {
               AV10error = "The generated Type is not a TimeBountyReceiving Type";
               cleanup();
               if (true) return;
            }
            AV14found = false;
            AV40GXV2 = 1;
            while ( AV40GXV2 <= AV15group_sdt.gxTpr_Timeconstrain.Count )
            {
               AV25oneTimeConstrain = ((GeneXus.Programs.wallet.registered.SdtGroup_SDT_TimeConstrainItem)AV15group_sdt.gxTpr_Timeconstrain.Item(AV40GXV2));
               if ( AV25oneTimeConstrain.gxTpr_Sequence == AV28sequence )
               {
                  AV9bountyRestoreDate = AV25oneTimeConstrain.gxTpr_Date;
                  GXt_int5 = AV8bountyResotreUnixTime;
                  GXt_dtime6 = DateTimeUtil.ResetTime( AV9bountyRestoreDate ) ;
                  new GeneXus.Programs.distributedcrypto.datetimetounixtime(context ).execute(  GXt_dtime6, out  GXt_int5) ;
                  AV8bountyResotreUnixTime = GXt_int5;
                  if ( AV15group_sdt.gxTpr_Amigroupowner )
                  {
                     GXt_char4 = AV10error;
                     new GeneXus.Programs.distributedcryptographylib.decryptjsonfor(context ).execute(  AV25oneTimeConstrain.gxTpr_Encryptedsecret,  AV25oneTimeConstrain.gxTpr_Encryptedkey,  AV12externalUser.gxTpr_Keyinfo.gxTpr_Privatekey, out  AV26secret, out  GXt_char4) ;
                     AV10error = GXt_char4;
                  }
                  AV14found = true;
                  if (true) break;
               }
               AV40GXV2 = (int)(AV40GXV2+1);
            }
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV10error)) )
            {
               cleanup();
               if (true) return;
            }
            if ( ! AV14found )
            {
               AV10error = "An address of the vault has no date";
               cleanup();
               if (true) return;
            }
            AV18input = new GeneXus.Programs.wallet.registered.SdtTimeVaultSpendInputs_TimeVaultSpendInput(context);
            AV21my_EC_PublicKey = "";
            AV41GXV3 = 1;
            while ( AV41GXV3 <= AV15group_sdt.gxTpr_Contact.Count )
            {
               AV24oneContact = ((GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem)AV15group_sdt.gxTpr_Contact.Item(AV41GXV3));
               if ( ! ( AV24oneContact.gxTpr_Contactid == AV24oneContact.gxTpr_Contactgroupid ) )
               {
                  GXt_char4 = AV10error;
                  new GeneXus.Programs.nbitcoin.createexpubtkey(context ).execute(  AV24oneContact.gxTpr_Extpubkeytimebountyreceiving,  AV22networkType,  "/"+StringUtil.Trim( StringUtil.Str( (decimal)(AV28sequence), 10, 0)), out  AV13extPubKeyInfo, out  GXt_char4) ;
                  AV10error = GXt_char4;
                  if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV10error)) )
                  {
                     cleanup();
                     if (true) return;
                  }
                  AV18input.gxTpr_Memberpubkeys.Add(StringUtil.Trim( AV13extPubKeyInfo.gxTpr_Ec_publickey), 0);
                  if ( ! AV15group_sdt.gxTpr_Amigroupowner && ( StringUtil.StrCmp(StringUtil.Trim( AV24oneContact.gxTpr_Contactusername), StringUtil.Trim( AV12externalUser.gxTpr_Userinfo.gxTpr_Username)) == 0 ) )
                  {
                     AV21my_EC_PublicKey = StringUtil.Trim( AV13extPubKeyInfo.gxTpr_Ec_publickey);
                  }
               }
               AV41GXV3 = (int)(AV41GXV3+1);
            }
            if ( ! AV15group_sdt.gxTpr_Amigroupowner && String.IsNullOrEmpty(StringUtil.RTrim( AV21my_EC_PublicKey)) )
            {
               AV10error = "This wallet is not a bounty member of this group";
               cleanup();
               if (true) return;
            }
            GXt_char4 = AV10error;
            new GeneXus.Programs.nbitcoin.createexpubtkey(context ).execute(  AV15group_sdt.gxTpr_Othergroup.gxTpr_Extpubkeytimebountyreceiving,  AV22networkType,  "/"+StringUtil.Trim( StringUtil.Str( (decimal)(AV28sequence), 10, 0)), out  AV13extPubKeyInfo, out  GXt_char4) ;
            AV10error = GXt_char4;
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV10error)) )
            {
               cleanup();
               if (true) return;
            }
            AV18input.gxTpr_Ownerpubkey = StringUtil.Trim( AV13extPubKeyInfo.gxTpr_Ec_publickey);
            AV18input.gxTpr_Unixtime = AV8bountyResotreUnixTime;
            AV18input.gxTpr_Secret = StringUtil.Trim( AV26secret);
            AV18input.gxTpr_Txhex = AV23oneAddressHistory.gxTpr_Receivedtransactionhex;
            AV18input.gxTpr_Vout = (int)(AV23oneAddressHistory.gxTpr_Recivedn);
            AV18input.gxTpr_Sequence = (int)(AV28sequence);
            if ( ! AV11estimateOnly && ! AV37onRuby )
            {
               GXt_char4 = "";
               new GeneXus.Programs.wallet.getprivatekeyfromaddresshistory(context ).execute(  AV23oneAddressHistory, out  GXt_char4) ;
               AV18input.gxTpr_Privatekey = GXt_char4;
            }
            AV19inputs.Add(AV18input, 0);
            AV39GXV1 = (int)(AV39GXV1+1);
         }
         AV36feeForSpend = AV31transactionFee;
         if ( AV11estimateOnly && ( AV36feeForSpend <= Convert.ToDecimal( 0 )) )
         {
            AV36feeForSpend = 0.00001m;
         }
         if ( AV37onRuby && ! AV11estimateOnly )
         {
            AV20jsonText = AV30timeVaultProcessor.buildspendwithruby(StringUtil.Trim( AV38wallet.gxTpr_Rubydevice), AV19inputs.ToJSonString(false), StringUtil.Trim( AV27sendTo), StringUtil.Trim( StringUtil.Str( AV36feeForSpend, 17, 8)), AV15group_sdt.gxTpr_Amigroupowner, AV22networkType);
         }
         else
         {
            AV20jsonText = AV30timeVaultProcessor.buildspend(AV19inputs.ToJSonString(false), StringUtil.Trim( AV27sendTo), StringUtil.Trim( StringUtil.Str( AV36feeForSpend, 17, 8)), AV15group_sdt.gxTpr_Amigroupowner, AV11estimateOnly, AV22networkType);
         }
         AV19inputs = new GXBaseCollection<GeneXus.Programs.wallet.registered.SdtTimeVaultSpendInputs_TimeVaultSpendInput>( context, "TimeVaultSpendInput", "distributedcryptography");
         AV29spendResult.FromJSonString(AV20jsonText, null);
         if ( ! AV29spendResult.gxTpr_Success )
         {
            AV10error = AV29spendResult.gxTpr_Error;
            cleanup();
            if (true) return;
         }
         AV34virtualSize = AV29spendResult.gxTpr_Vsize;
         if ( AV11estimateOnly )
         {
            AV33verified = false;
            AV16hexTransaction = "";
         }
         else
         {
            AV33verified = true;
            AV16hexTransaction = AV29spendResult.gxTpr_Txhex;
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
         AV16hexTransaction = "";
         AV10error = "";
         AV35walletInfo = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         GXt_SdtWalletInfo1 = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         AV38wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet2 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV12externalUser = new GeneXus.Programs.distcrypt.SdtExternalUser(context);
         GXt_SdtExternalUser3 = new GeneXus.Programs.distcrypt.SdtExternalUser(context);
         AV26secret = "";
         AV19inputs = new GXBaseCollection<GeneXus.Programs.wallet.registered.SdtTimeVaultSpendInputs_TimeVaultSpendInput>( context, "TimeVaultSpendInput", "distributedcryptography");
         AV23oneAddressHistory = new GeneXus.Programs.wallet.SdtSDTAddressHistory(context);
         AV25oneTimeConstrain = new GeneXus.Programs.wallet.registered.SdtGroup_SDT_TimeConstrainItem(context);
         AV9bountyRestoreDate = DateTime.MinValue;
         GXt_dtime6 = (DateTime)(DateTime.MinValue);
         AV18input = new GeneXus.Programs.wallet.registered.SdtTimeVaultSpendInputs_TimeVaultSpendInput(context);
         AV21my_EC_PublicKey = "";
         AV24oneContact = new GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem(context);
         AV13extPubKeyInfo = new GeneXus.Programs.nbitcoin.SdtExtPubKeyInfo(context);
         GXt_char4 = "";
         AV20jsonText = "";
         AV30timeVaultProcessor = new GeneXus.Programs.distributedcryptographylib.SdtTimeVaultProcessor(context);
         AV29spendResult = new GeneXus.Programs.wallet.registered.SdtDelegatedSpendResult(context);
         /* GeneXus formulas. */
      }

      private int AV39GXV1 ;
      private int AV40GXV2 ;
      private int AV41GXV3 ;
      private long AV34virtualSize ;
      private long AV28sequence ;
      private long AV8bountyResotreUnixTime ;
      private long GXt_int5 ;
      private decimal AV31transactionFee ;
      private decimal AV17inSendCoins ;
      private decimal AV36feeForSpend ;
      private string AV22networkType ;
      private string AV27sendTo ;
      private string AV10error ;
      private string AV26secret ;
      private string AV21my_EC_PublicKey ;
      private string GXt_char4 ;
      private DateTime GXt_dtime6 ;
      private DateTime AV9bountyRestoreDate ;
      private bool AV11estimateOnly ;
      private bool AV33verified ;
      private bool AV37onRuby ;
      private bool AV14found ;
      private string AV16hexTransaction ;
      private string AV20jsonText ;
      private GeneXus.Programs.wallet.registered.SdtGroup_SDT AV15group_sdt ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> AV32transactionsToSend ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP6_transactionsToSend ;
      private GeneXus.Programs.wallet.SdtWalletInfo AV35walletInfo ;
      private GeneXus.Programs.wallet.SdtWalletInfo GXt_SdtWalletInfo1 ;
      private GeneXus.Programs.wallet.SdtWallet AV38wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet2 ;
      private GeneXus.Programs.distcrypt.SdtExternalUser AV12externalUser ;
      private GeneXus.Programs.distcrypt.SdtExternalUser GXt_SdtExternalUser3 ;
      private GXBaseCollection<GeneXus.Programs.wallet.registered.SdtTimeVaultSpendInputs_TimeVaultSpendInput> AV19inputs ;
      private GeneXus.Programs.wallet.SdtSDTAddressHistory AV23oneAddressHistory ;
      private GeneXus.Programs.wallet.registered.SdtGroup_SDT_TimeConstrainItem AV25oneTimeConstrain ;
      private GeneXus.Programs.wallet.registered.SdtTimeVaultSpendInputs_TimeVaultSpendInput AV18input ;
      private GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem AV24oneContact ;
      private GeneXus.Programs.nbitcoin.SdtExtPubKeyInfo AV13extPubKeyInfo ;
      private GeneXus.Programs.distributedcryptographylib.SdtTimeVaultProcessor AV30timeVaultProcessor ;
      private GeneXus.Programs.wallet.registered.SdtDelegatedSpendResult AV29spendResult ;
      private long aP7_virtualSize ;
      private string aP8_hexTransaction ;
      private bool aP9_verified ;
      private string aP10_error ;
   }

}
