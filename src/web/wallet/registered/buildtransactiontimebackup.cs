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
   public class buildtransactiontimebackup : GXProcedure
   {
      public buildtransactiontimebackup( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public buildtransactiontimebackup( IGxContext context )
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
         this.AV19group_sdt = aP0_group_sdt;
         this.AV108estimateOnly = aP1_estimateOnly;
         this.AV66transactionFee = aP2_transactionFee;
         this.AV25networkType = aP3_networkType;
         this.AV22inSendCoins = aP4_inSendCoins;
         this.AV56sendTo = aP5_sendTo;
         this.AV67transactionsToSend = aP6_transactionsToSend;
         this.AV69virtualSize = 0 ;
         this.AV20hexTransaction = "" ;
         this.AV68verified = false ;
         this.AV12error = "" ;
         initialize();
         ExecuteImpl();
         aP6_transactionsToSend=this.AV67transactionsToSend;
         aP7_virtualSize=this.AV69virtualSize;
         aP8_hexTransaction=this.AV20hexTransaction;
         aP9_verified=this.AV68verified;
         aP10_error=this.AV12error;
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
         return AV12error ;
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
         this.AV19group_sdt = aP0_group_sdt;
         this.AV108estimateOnly = aP1_estimateOnly;
         this.AV66transactionFee = aP2_transactionFee;
         this.AV25networkType = aP3_networkType;
         this.AV22inSendCoins = aP4_inSendCoins;
         this.AV56sendTo = aP5_sendTo;
         this.AV67transactionsToSend = aP6_transactionsToSend;
         this.AV69virtualSize = 0 ;
         this.AV20hexTransaction = "" ;
         this.AV68verified = false ;
         this.AV12error = "" ;
         SubmitImpl();
         aP6_transactionsToSend=this.AV67transactionsToSend;
         aP7_virtualSize=this.AV69virtualSize;
         aP8_hexTransaction=this.AV20hexTransaction;
         aP9_verified=this.AV68verified;
         aP10_error=this.AV12error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         if ( AV19group_sdt.gxTpr_Grouptype == 25 )
         {
            new GeneXus.Programs.wallet.registered.buildtransactiontimevaultsegwit(context ).execute(  AV19group_sdt,  AV108estimateOnly,  AV66transactionFee,  AV25networkType,  AV22inSendCoins,  AV56sendTo, ref  AV67transactionsToSend, out  AV69virtualSize, out  AV20hexTransaction, out  AV68verified, out  AV12error) ;
            cleanup();
            if (true) return;
         }
         /* User Code */
          NBitcoin.Network network;
         /* User Code */
          network = NBitcoin.Network.Main;
         /* User Code */
          string tx_hex;
         /* User Code */
          NBitcoin.Transaction tx;
         /* User Code */
          NBitcoin.Key privateKey;
         /* User Code */
          var all_keys = new System.Collections.Generic.List<NBitcoin.Key>();
         /* User Code */
          var spentAllOutputsIn = new System.Collections.Generic.List<NBitcoin.TxOut>();
         /* User Code */
          var AllTreeInfo = new System.Collections.Generic.List<NBitcoin.TaprootSpendInfo>();
         /* User Code */
          var AllScripts = new System.Collections.Generic.List<NBitcoin.TapScript>();
         /* User Code */
          System.Collections.Generic.List<NBitcoin.Op> ops = new System.Collections.Generic.List<NBitcoin.Op>();
         /* User Code */
          var inputScripts = new System.Collections.Generic.List<NBitcoin.TapScript>();
         /* User Code */
          var inputSequences = new System.Collections.Generic.List<int>();
         AV55sendCoins = (decimal)(AV22inSendCoins-AV66transactionFee);
         GXt_SdtExternalUser1 = AV72externalUser;
         new GeneXus.Programs.distcrypt.getexternaluser(context ).execute( out  GXt_SdtExternalUser1) ;
         AV72externalUser = GXt_SdtExternalUser1;
         GXt_SdtWalletInfo2 = AV116walletInfo;
         new GeneXus.Programs.wallet.getwalletinfo(context ).execute( out  GXt_SdtWalletInfo2) ;
         AV116walletInfo = GXt_SdtWalletInfo2;
         AV109isRuby = false;
         if ( StringUtil.StrCmp(AV116walletInfo.gxTpr_Keystorage, "Ruby") == 0 )
         {
            AV109isRuby = true;
            if ( ! AV108estimateOnly )
            {
               GXt_SdtWallet3 = AV115wallet;
               new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet3) ;
               AV115wallet = GXt_SdtWallet3;
               AV111rubyDevice = StringUtil.Trim( AV115wallet.gxTpr_Rubydevice);
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV111rubyDevice)) )
               {
                  AV12error = "This Ruby wallet has no Ruby device";
                  cleanup();
                  if (true) return;
               }
            }
         }
         if ( ! AV19group_sdt.gxTpr_Amigroupowner )
         {
            GXt_char4 = AV12error;
            new GeneXus.Programs.distributedcryptographylib.decryptjsonfor(context ).execute(  AV19group_sdt.gxTpr_Encryptedtextshare,  AV19group_sdt.gxTpr_Encpassword,  AV72externalUser.gxTpr_Groupskeyinfo.gxTpr_Privatekey, out  AV71secret, out  GXt_char4) ;
            AV12error = GXt_char4;
         }
         /* User Code */
          try
         /* User Code */
          {
         if ( StringUtil.StrCmp(AV25networkType, "MainNet") == 0 )
         {
            /* User Code */
             network = NBitcoin.Network.Main;
         }
         else if ( StringUtil.StrCmp(AV25networkType, "TestNet") == 0 )
         {
            /* User Code */
             network = NBitcoin.Network.TestNet;
         }
         else if ( StringUtil.StrCmp(AV25networkType, "RegTest") == 0 )
         {
            /* User Code */
             network = NBitcoin.Network.RegTest;
         }
         else
         {
            AV12error = "Network Type not sopported";
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV12error)) )
         {
            /* User Code */
             var spender = network.CreateTransaction();
            AV61signatureContacts = new GXBaseCollection<GeneXus.Programs.wallet.SdtMultiSigSignatureData>( context, "MultiSigSignatureData", "distributedcryptography");
            AV117GXV1 = 1;
            while ( AV117GXV1 <= AV67transactionsToSend.Count )
            {
               AV34oneAddressHistory = ((GeneXus.Programs.wallet.SdtSDTAddressHistory)AV67transactionsToSend.Item(AV117GXV1));
               AV18generatedType = AV34oneAddressHistory.gxTpr_Addressgeneratedtype;
               AV58sequence = AV34oneAddressHistory.gxTpr_Addresscreationsequence;
               AV31numPeers = (short)(AV19group_sdt.gxTpr_Contact.Count);
               AV118GXV2 = 1;
               while ( AV118GXV2 <= AV19group_sdt.gxTpr_Timeconstrain.Count )
               {
                  AV73oneTimeConstrain = ((GeneXus.Programs.wallet.registered.SdtGroup_SDT_TimeConstrainItem)AV19group_sdt.gxTpr_Timeconstrain.Item(AV118GXV2));
                  if ( AV73oneTimeConstrain.gxTpr_Sequence == AV58sequence )
                  {
                     AV74bountyRestoreDate = AV73oneTimeConstrain.gxTpr_Date;
                     GXt_int5 = AV83bountyResotreUnixTime;
                     GXt_dtime6 = DateTimeUtil.ResetTime( AV74bountyRestoreDate ) ;
                     new GeneXus.Programs.distributedcrypto.datetimetounixtime(context ).execute(  GXt_dtime6, out  GXt_int5) ;
                     AV83bountyResotreUnixTime = GXt_int5;
                     if ( AV19group_sdt.gxTpr_Amigroupowner )
                     {
                        GXt_char4 = AV12error;
                        new GeneXus.Programs.distributedcryptographylib.decryptjsonfor(context ).execute(  AV73oneTimeConstrain.gxTpr_Encryptedsecret,  AV73oneTimeConstrain.gxTpr_Encryptedkey,  AV72externalUser.gxTpr_Keyinfo.gxTpr_Privatekey, out  AV71secret, out  GXt_char4) ;
                        AV12error = GXt_char4;
                     }
                     if (true) break;
                  }
                  AV118GXV2 = (int)(AV118GXV2+1);
               }
               AV24items = (GxSimpleCollection<string>)(new GxSimpleCollection<string>());
               AV107my_EC_PublicKey = "";
               AV119GXV3 = 1;
               while ( AV119GXV3 <= AV19group_sdt.gxTpr_Contact.Count )
               {
                  AV35oneContact = ((GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem)AV19group_sdt.gxTpr_Contact.Item(AV119GXV3));
                  if ( ( ( AV19group_sdt.gxTpr_Grouptype == 20 ) || ( AV19group_sdt.gxTpr_Grouptype == 25 ) ) && ! ( AV35oneContact.gxTpr_Contactid == AV35oneContact.gxTpr_Contactgroupid ) )
                  {
                     if ( (Convert.ToDecimal( AV18generatedType ) == NumberUtil.Val( "4", ".") ) )
                     {
                        AV14extendedPublicKey = AV35oneContact.gxTpr_Extpubkeytimebountyreceiving;
                        AV42ownerPublicKey = AV19group_sdt.gxTpr_Othergroup.gxTpr_Extpubkeytimebountyreceiving;
                     }
                     else
                     {
                        AV12error = "The generated Type is not a TimeBountyReceiving Type";
                        cleanup();
                        if (true) return;
                     }
                     GXt_char4 = AV12error;
                     new GeneXus.Programs.nbitcoin.createexpubtkey(context ).execute(  AV14extendedPublicKey,  AV25networkType,  AV9base_char+StringUtil.Trim( StringUtil.Str( (decimal)(AV58sequence), 10, 0)), out  AV15extPubKeyInfo, out  GXt_char4) ;
                     AV12error = GXt_char4;
                     if ( String.IsNullOrEmpty(StringUtil.RTrim( AV12error)) )
                     {
                        AV24items.Add(StringUtil.Trim( AV15extPubKeyInfo.gxTpr_Ec_publickey), 0);
                        if ( ! AV19group_sdt.gxTpr_Amigroupowner )
                        {
                           if ( StringUtil.StrCmp(StringUtil.Trim( AV35oneContact.gxTpr_Contactusername), StringUtil.Trim( AV72externalUser.gxTpr_Userinfo.gxTpr_Username)) == 0 )
                           {
                              AV107my_EC_PublicKey = StringUtil.Trim( AV15extPubKeyInfo.gxTpr_Ec_publickey);
                           }
                        }
                     }
                     else
                     {
                        if (true) break;
                     }
                  }
                  AV119GXV3 = (int)(AV119GXV3+1);
               }
               if ( ! AV19group_sdt.gxTpr_Amigroupowner && String.IsNullOrEmpty(StringUtil.RTrim( AV107my_EC_PublicKey)) )
               {
                  AV12error = "This wallet is not a bounty member of this group";
                  cleanup();
                  if (true) return;
               }
               GXt_char4 = AV12error;
               new GeneXus.Programs.nbitcoin.createexpubtkey(context ).execute(  AV42ownerPublicKey,  AV25networkType,  AV9base_char+StringUtil.Trim( StringUtil.Str( (decimal)(AV58sequence), 10, 0)), out  AV15extPubKeyInfo, out  GXt_char4) ;
               AV12error = GXt_char4;
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV12error)) )
               {
                  AV42ownerPublicKey = AV15extPubKeyInfo.gxTpr_Ec_publickey;
               }
               else
               {
                  cleanup();
                  if (true) return;
               }
               AV24items.Sort("");
               AV30numOfScripts = (short)(AV24items.Count);
               /* User Code */
                var howManyScripts = AV30numOfScripts;
               /* User Code */
                var Scripts = new NBitcoin.TapScript[howManyScripts];
               /* User Code */
                string pubKeyString;
               /* User Code */
                int i;
               /* User Code */
                var secret = Convert.FromBase64String(AV71secret);
               /* User Code */
                var secret_sha256 = NBitcoin.Crypto.Hashes.DoubleSHA256(secret);
               /* User Code */
                NBitcoin.LockTime target = (int) AV83bountyResotreUnixTime;
               /* User Code */
                var scriptWeightsList = new System.Collections.Generic.List<(UInt32, NBitcoin.TapScript)>();
               /* User Code */
                var probability = (uint)(100 / howManyScripts);
               AV21i = 0;
               AV120GXV4 = 1;
               while ( AV120GXV4 <= AV24items.Count )
               {
                  AV36oneItem = AV24items.GetString(AV120GXV4);
                  /* User Code */
                   ops.Clear();
                  /* User Code */
                   pubKeyString = AV36oneItem;
                  if ( ! AV19group_sdt.gxTpr_Amigroupowner )
                  {
                     if ( StringUtil.StrCmp(StringUtil.Trim( AV107my_EC_PublicKey), StringUtil.Trim( AV36oneItem)) == 0 )
                     {
                        AV51s = AV21i;
                     }
                  }
                  /* User Code */
                   var xonlypubk = NBitcoin.Secp256k1.ECPubKey.Create(NBitcoin.DataEncoders.Encoders.Hex.DecodeData(pubKeyString)).ToXOnlyPubKey();
                  /* User Code */
                   ops.Add(NBitcoin.Op.GetPushOp(target.Value));
                  /* User Code */
                   ops.Add(NBitcoin.OpcodeType.OP_CHECKLOCKTIMEVERIFY);
                  /* User Code */
                   ops.Add(NBitcoin.OpcodeType.OP_DROP);
                  /* User Code */
                   ops.Add(NBitcoin.OpcodeType.OP_HASH256);
                  /* User Code */
                   ops.Add(NBitcoin.Op.GetPushOp(secret_sha256.ToBytes()));
                  /* User Code */
                   ops.Add(NBitcoin.OpcodeType.OP_EQUALVERIFY);
                  /* User Code */
                   ops.Add(NBitcoin.Op.GetPushOp(xonlypubk.ToBytes()));
                  /* User Code */
                   ops.Add(NBitcoin.OpcodeType.OP_CHECKSIG);
                  /* User Code */
                   i = AV21i;
                  /* User Code */
                   Scripts[i] = new NBitcoin.Script(ops).ToTapScript(NBitcoin.TapLeafVersion.C0);
                  /* User Code */
                   AllScripts.Add(Scripts[i]);
                  /* User Code */
                   scriptWeightsList.Add((probability, Scripts[i]));
                  AV21i = (int)(AV21i+1);
                  AV120GXV4 = (int)(AV120GXV4+1);
               }
               /* User Code */
                var scriptWeights = scriptWeightsList.ToArray();
               /* User Code */
                var ownerKeyString = AV42ownerPublicKey;
               /* User Code */
                var ec_PubKey = NBitcoin.Secp256k1.ECPubKey.Create(NBitcoin.DataEncoders.Encoders.Hex.DecodeData(ownerKeyString));
               /* User Code */
                var xOnlyFromPubkey = ec_PubKey.ToXOnlyPubKey();
               /* User Code */
                var tapIntFromEC = new NBitcoin.TaprootInternalPubKey(xOnlyFromPubkey.ToBytes());
               /* User Code */
                var treeInfo = NBitcoin.TaprootSpendInfo.WithHuffmanTree(tapIntFromEC, scriptWeights);
               /* User Code */
                AllTreeInfo.Add(treeInfo);
               /* User Code */
                inputSequences.Add((int)AV58sequence);
               if ( ! AV19group_sdt.gxTpr_Amigroupowner )
               {
                  /* User Code */
                   inputScripts.Add(Scripts[(int)AV51s]);
               }
               if ( ! AV108estimateOnly && ! AV109isRuby )
               {
                  GXt_char4 = AV44privateKey;
                  new GeneXus.Programs.wallet.getprivatekeyfromaddresshistory(context ).execute(  AV34oneAddressHistory, out  GXt_char4) ;
                  AV44privateKey = GXt_char4;
                  /* User Code */
                   string hexPrivateKey = AV44privateKey;
                  /* User Code */
                   byte[] Keybytes = NBitcoin.DataEncoders.Encoders.Hex.DecodeData(hexPrivateKey);
                  /* User Code */
                  	privateKey = new NBitcoin.Key(Keybytes);
                  /* User Code */
                   all_keys.Add(privateKey);
               }
               AV46receivedTransactionHex = AV34oneAddressHistory.gxTpr_Receivedtransactionhex;
               /* User Code */
                tx_hex = AV46receivedTransactionHex;
               /* User Code */
                tx = NBitcoin.Transaction.Parse(tx_hex, network);
               AV45receivedIn = 0;
               /* User Code */
                foreach (var output in tx.Outputs.AsIndexedOutputs())
               /* User Code */
                	{
               if ( AV45receivedIn == AV34oneAddressHistory.gxTpr_Recivedn )
               {
                  /* User Code */
                   		spender.Inputs.Add(new NBitcoin.OutPoint(tx, output.N));
                  /* User Code */
                   		spentAllOutputsIn.Add(output.TxOut);
               }
               AV45receivedIn = (long)(AV45receivedIn+1);
               /* User Code */
                	}
               AV65totalInUTXOs = (decimal)(AV65totalInUTXOs+(AV34oneAddressHistory.gxTpr_Balance));
               AV61signatureContacts.Add(AV59signatureContact, 0);
               AV117GXV1 = (int)(AV117GXV1+1);
            }
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV12error)) )
            {
               /* User Code */
                var destination = NBitcoin.BitcoinAddress.Create(AV56sendTo, network);
               /* User Code */
                NBitcoin.TxOut[] spentOutputsIn = spentAllOutputsIn.ToArray();
               AV57sendTotal = (decimal)(AV65totalInUTXOs-AV66transactionFee);
               /* User Code */
                spender.Outputs.Add(NBitcoin.Money.Coins((decimal)AV57sendTotal), destination);
               /* User Code */
                var sighash = NBitcoin.TaprootSigHash.All | NBitcoin.TaprootSigHash.AnyoneCanPay;
               if ( AV109isRuby )
               {
                  /* User Code */
                   sighash = NBitcoin.TaprootSigHash.Default;
               }
               /* User Code */
                var allTreeInfoArray = AllTreeInfo.ToArray();
               /* User Code */
                var allkeysarray = all_keys.ToArray();
               /* User Code */
                var allScriptsArray = AllScripts.ToArray();
               if ( AV19group_sdt.gxTpr_Amigroupowner )
               {
                  if ( AV109isRuby && ! AV108estimateOnly )
                  {
                     /* User Code */
                      var rubyInputs = new System.Collections.Generic.List<object>();
                     /* User Code */
                      for (int i = 0; i < spender.Inputs.Count; i++)
                     /* User Code */
                      rubyInputs.Add(new { ScriptPubKey = spentOutputsIn[i].ScriptPubKey.ToHex(), AmountSats = spentOutputsIn[i].Value.Satoshi, Sequence = inputSequences[i], LeafScript = "", ControlBlock = "", MerkleRoot = NBitcoin.DataEncoders.Encoders.Hex.EncodeData(allTreeInfoArray[i].MerkleRoot.ToBytes()) });
                     /* User Code */
                      AV112rubyInputsJson = System.Text.Json.JsonSerializer.Serialize(rubyInputs);
                     /* User Code */
                      AV114rubyTxHex = spender.ToHex();
                     AV110jsonText = AV113rubyProcessor.signtimebounty(AV111rubyDevice, AV25networkType, AV114rubyTxHex, AV112rubyInputsJson);
                     /* User Code */
                      var rubyResult = System.Text.Json.JsonDocument.Parse(AV110jsonText).RootElement;
                     /* User Code */
                      if (!rubyResult.GetProperty("success").GetBoolean()) AV12error = rubyResult.GetProperty("error").GetString();
                     /* User Code */
                      else for (int i = 0; i < spender.Inputs.Count; i++)
                     /* User Code */
                      spender.Inputs[i].WitScript = new NBitcoin.WitScript(NBitcoin.Op.GetPushOp(NBitcoin.DataEncoders.Encoders.Hex.DecodeData(rubyResult.GetProperty("signatures")[i].GetString())));
                     if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV12error)) )
                     {
                        cleanup();
                        if (true) return;
                     }
                  }
                  else
                  {
                     /* User Code */
                      for (int i = 0; i < spender.Inputs.Count; i++)
                     /* User Code */
                      {
                     /* User Code */
                      var extectionDataKeySpend = new NBitcoin.TaprootExecutionData(i) { SigHash = sighash };
                     /* User Code */
                      var hashKeySpend = spender.GetSignatureHashTaproot(spentOutputsIn, extectionDataKeySpend);
                     /* User Code */
                      byte[] sigBytes = new byte[65];
                     /* User Code */
                      if (!AV108estimateOnly) sigBytes = allkeysarray[i].SignTaprootKeySpend(hashKeySpend, allTreeInfoArray[i].MerkleRoot, sighash).ToBytes();
                     /* User Code */
                      spender.Inputs[i].WitScript = new NBitcoin.WitScript(NBitcoin.Op.GetPushOp(sigBytes));
                     /* User Code */
                      }
                  }
               }
               else
               {
                  /* User Code */
                   var s = AV51s;
                  /* User Code */
                   NBitcoin.LockTime target = (int) AV83bountyResotreUnixTime;
                  /* User Code */
                   spender.LockTime = target;
                  /* User Code */
                   var secret = Convert.FromBase64String(AV71secret);
                  /* User Code */
                   for (int i = 0; i < spender.Inputs.Count; i++)
                  /* User Code */
                   spender.Inputs[i].Sequence = 1;
                  if ( AV109isRuby && ! AV108estimateOnly )
                  {
                     /* User Code */
                      var rubyInputs = new System.Collections.Generic.List<object>();
                     /* User Code */
                      for (int i = 0; i < spender.Inputs.Count; i++)
                     /* User Code */
                      rubyInputs.Add(new { ScriptPubKey = spentOutputsIn[i].ScriptPubKey.ToHex(), AmountSats = spentOutputsIn[i].Value.Satoshi, Sequence = inputSequences[i], LeafScript = inputScripts[i].Script.ToHex(), ControlBlock = NBitcoin.DataEncoders.Encoders.Hex.EncodeData(allTreeInfoArray[i].GetControlBlock(inputScripts[i]).ToBytes()), MerkleRoot = "" });
                     /* User Code */
                      AV112rubyInputsJson = System.Text.Json.JsonSerializer.Serialize(rubyInputs);
                     /* User Code */
                      AV114rubyTxHex = spender.ToHex();
                     AV110jsonText = AV113rubyProcessor.signtimebounty(AV111rubyDevice, AV25networkType, AV114rubyTxHex, AV112rubyInputsJson);
                     /* User Code */
                      var rubyResult = System.Text.Json.JsonDocument.Parse(AV110jsonText).RootElement;
                     /* User Code */
                      if (!rubyResult.GetProperty("success").GetBoolean()) AV12error = rubyResult.GetProperty("error").GetString();
                     /* User Code */
                      else for (int i = 0; i < spender.Inputs.Count; i++)
                     /* User Code */
                      spender.Inputs[i].WitScript = new NBitcoin.WitScript(NBitcoin.Op.GetPushOp(NBitcoin.DataEncoders.Encoders.Hex.DecodeData(rubyResult.GetProperty("signatures")[i].GetString())), NBitcoin.Op.GetPushOp(secret), NBitcoin.Op.GetPushOp(inputScripts[i].Script.ToBytes()), NBitcoin.Op.GetPushOp(allTreeInfoArray[i].GetControlBlock(inputScripts[i]).ToBytes()));
                     if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV12error)) )
                     {
                        cleanup();
                        if (true) return;
                     }
                  }
                  else
                  {
                     /* User Code */
                      for (int i = 0; i < spender.Inputs.Count; i++)
                     /* User Code */
                      {
                     /* User Code */
                      var extectionDataScriptSpend = new NBitcoin.TaprootExecutionData(i, inputScripts[i].LeafHash) { SigHash = sighash };
                     /* User Code */
                      var hashScriptSpend = spender.GetSignatureHashTaproot(spentOutputsIn, extectionDataScriptSpend);
                     /* User Code */
                      byte[] sigBytes = new byte[65];
                     /* User Code */
                      if (!AV108estimateOnly) sigBytes = allkeysarray[i].SignTaprootScriptSpend(hashScriptSpend, sighash).ToBytes();
                     /* User Code */
                      spender.Inputs[i].WitScript = new NBitcoin.WitScript(NBitcoin.Op.GetPushOp(sigBytes), NBitcoin.Op.GetPushOp(secret), NBitcoin.Op.GetPushOp(inputScripts[i].Script.ToBytes()), NBitcoin.Op.GetPushOp(allTreeInfoArray[i].GetControlBlock(inputScripts[i]).ToBytes()));
                     /* User Code */
                      }
                  }
               }
               /* User Code */
                AV69virtualSize = spender.GetVirtualSize();
               if ( AV108estimateOnly )
               {
                  AV68verified = false;
                  AV20hexTransaction = "";
                  cleanup();
                  if (true) return;
               }
               /* User Code */
                var validator = spender.CreateValidator(spentOutputsIn);
               /* User Code */
                var success = true;
               /* User Code */
                for (int i = 0; i < spender.Inputs.Count; i++)
               /* User Code */
                if (validator.ValidateInput(i).Error is not null) success = false;
               /* User Code */
                AV68verified = success;
               /* User Code */
                AV20hexTransaction = spender.ToHex();
               if ( ! AV68verified )
               {
                  AV12error = "Transaction is not Verified";
               }
            }
         }
         /* User Code */
         	}
         /* User Code */
         	catch (Exception ex)
         /* User Code */
         	{
         /* User Code */
         		AV12error = ex.Message.ToString();
         /* User Code */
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
         AV20hexTransaction = "";
         AV12error = "";
         AV72externalUser = new GeneXus.Programs.distcrypt.SdtExternalUser(context);
         GXt_SdtExternalUser1 = new GeneXus.Programs.distcrypt.SdtExternalUser(context);
         AV116walletInfo = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         GXt_SdtWalletInfo2 = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         AV115wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet3 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV111rubyDevice = "";
         AV71secret = "";
         AV61signatureContacts = new GXBaseCollection<GeneXus.Programs.wallet.SdtMultiSigSignatureData>( context, "MultiSigSignatureData", "distributedcryptography");
         AV34oneAddressHistory = new GeneXus.Programs.wallet.SdtSDTAddressHistory(context);
         AV73oneTimeConstrain = new GeneXus.Programs.wallet.registered.SdtGroup_SDT_TimeConstrainItem(context);
         AV74bountyRestoreDate = DateTime.MinValue;
         GXt_dtime6 = (DateTime)(DateTime.MinValue);
         AV24items = new GxSimpleCollection<string>();
         AV107my_EC_PublicKey = "";
         AV35oneContact = new GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem(context);
         AV14extendedPublicKey = "";
         AV42ownerPublicKey = "";
         AV9base_char = "";
         AV15extPubKeyInfo = new GeneXus.Programs.nbitcoin.SdtExtPubKeyInfo(context);
         AV36oneItem = "";
         AV44privateKey = "";
         GXt_char4 = "";
         AV46receivedTransactionHex = "";
         AV59signatureContact = new GeneXus.Programs.wallet.SdtMultiSigSignatureData(context);
         AV112rubyInputsJson = "";
         AV114rubyTxHex = "";
         AV110jsonText = "";
         AV113rubyProcessor = new GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor(context);
         /* GeneXus formulas. */
      }

      private short AV18generatedType ;
      private short AV31numPeers ;
      private short AV30numOfScripts ;
      private int AV117GXV1 ;
      private int AV118GXV2 ;
      private int AV119GXV3 ;
      private int AV21i ;
      private int AV120GXV4 ;
      private int AV51s ;
      private long AV69virtualSize ;
      private long AV58sequence ;
      private long AV83bountyResotreUnixTime ;
      private long GXt_int5 ;
      private long AV45receivedIn ;
      private decimal AV66transactionFee ;
      private decimal AV22inSendCoins ;
      private decimal AV55sendCoins ;
      private decimal AV65totalInUTXOs ;
      private decimal AV57sendTotal ;
      private string AV25networkType ;
      private string AV56sendTo ;
      private string AV12error ;
      private string AV71secret ;
      private string AV107my_EC_PublicKey ;
      private string AV14extendedPublicKey ;
      private string AV42ownerPublicKey ;
      private string AV9base_char ;
      private string AV36oneItem ;
      private string AV44privateKey ;
      private string GXt_char4 ;
      private DateTime GXt_dtime6 ;
      private DateTime AV74bountyRestoreDate ;
      private bool AV108estimateOnly ;
      private bool AV68verified ;
      private bool AV109isRuby ;
      private string AV20hexTransaction ;
      private string AV46receivedTransactionHex ;
      private string AV112rubyInputsJson ;
      private string AV114rubyTxHex ;
      private string AV110jsonText ;
      private string AV111rubyDevice ;
      private GeneXus.Programs.wallet.registered.SdtGroup_SDT AV19group_sdt ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> AV67transactionsToSend ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtSDTAddressHistory> aP6_transactionsToSend ;
      private GeneXus.Programs.distcrypt.SdtExternalUser AV72externalUser ;
      private GeneXus.Programs.distcrypt.SdtExternalUser GXt_SdtExternalUser1 ;
      private GeneXus.Programs.wallet.SdtWalletInfo AV116walletInfo ;
      private GeneXus.Programs.wallet.SdtWalletInfo GXt_SdtWalletInfo2 ;
      private GeneXus.Programs.wallet.SdtWallet AV115wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet3 ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtMultiSigSignatureData> AV61signatureContacts ;
      private GeneXus.Programs.wallet.SdtSDTAddressHistory AV34oneAddressHistory ;
      private GeneXus.Programs.wallet.registered.SdtGroup_SDT_TimeConstrainItem AV73oneTimeConstrain ;
      private GxSimpleCollection<string> AV24items ;
      private GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem AV35oneContact ;
      private GeneXus.Programs.nbitcoin.SdtExtPubKeyInfo AV15extPubKeyInfo ;
      private GeneXus.Programs.wallet.SdtMultiSigSignatureData AV59signatureContact ;
      private GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor AV113rubyProcessor ;
      private long aP7_virtualSize ;
      private string aP8_hexTransaction ;
      private bool aP9_verified ;
      private string aP10_error ;
   }

}
