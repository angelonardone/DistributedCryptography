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
   public class checkdevicewalletgroup : GXProcedure
   {
      public checkdevicewalletgroup( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public checkdevicewalletgroup( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( short aP0_groupType ,
                           short aP1_subGroupType ,
                           bool aP2_amIgroupOwner ,
                           out string aP3_error )
      {
         this.AV12groupType = aP0_groupType;
         this.AV13subGroupType = aP1_subGroupType;
         this.AV8amIgroupOwner = aP2_amIgroupOwner;
         this.AV10error = "" ;
         initialize();
         ExecuteImpl();
         aP3_error=this.AV10error;
      }

      public string executeUdp( short aP0_groupType ,
                                short aP1_subGroupType ,
                                bool aP2_amIgroupOwner )
      {
         execute(aP0_groupType, aP1_subGroupType, aP2_amIgroupOwner, out aP3_error);
         return AV10error ;
      }

      public void executeSubmit( short aP0_groupType ,
                                 short aP1_subGroupType ,
                                 bool aP2_amIgroupOwner ,
                                 out string aP3_error )
      {
         this.AV12groupType = aP0_groupType;
         this.AV13subGroupType = aP1_subGroupType;
         this.AV8amIgroupOwner = aP2_amIgroupOwner;
         this.AV10error = "" ;
         SubmitImpl();
         aP3_error=this.AV10error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV10error = "";
         GXt_SdtWalletInfo1 = AV14walletInfo;
         new GeneXus.Programs.wallet.getwalletinfo(context ).execute( out  GXt_SdtWalletInfo1) ;
         AV14walletInfo = GXt_SdtWalletInfo1;
         if ( ( StringUtil.StrCmp(AV14walletInfo.gxTpr_Keystorage, "Trezor") == 0 ) || ( StringUtil.StrCmp(AV14walletInfo.gxTpr_Keystorage, "Jade") == 0 ) )
         {
            if ( StringUtil.StrCmp(AV14walletInfo.gxTpr_Keystorage, "Trezor") == 0 )
            {
               AV9deviceName = "Trezor";
            }
            else
            {
               AV9deviceName = "Jade";
            }
            if ( ( AV12groupType == 40 ) || ( AV12groupType == 70 ) )
            {
            }
            else if ( AV12groupType == 50 )
            {
               GXt_SdtExtKeyInfo2 = AV11extKeyInfoBIP48;
               new GeneXus.Programs.wallet.getextkeybip48(context ).execute( out  GXt_SdtExtKeyInfo2) ;
               AV11extKeyInfoBIP48 = GXt_SdtExtKeyInfo2;
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV11extKeyInfoBIP48.gxTpr_Extended.gxTpr_Nuterpublickey)) )
               {
                  AV10error = "This " + AV9deviceName + " wallet has no Multi Signature keys (m/48') in this session: close the wallet and open it again with the " + AV9deviceName + " connected";
               }
            }
            else if ( AV12groupType == 10 )
            {
               if ( AV8amIgroupOwner )
               {
                  AV10error = "A " + AV9deviceName + " wallet can not be backed up in a group: the " + AV9deviceName + " never gives its seed. Keep its recovery words safe instead (you can still keep the backup of another wallet as a member)";
               }
            }
            else if ( ( AV12groupType == 20 ) || ( AV12groupType == 25 ) )
            {
               if ( AV8amIgroupOwner )
               {
                  AV10error = "A " + AV9deviceName + " wallet can not have a Time Encrypted Vault: the " + AV9deviceName + " never gives its seed";
               }
               else
               {
                  if ( AV13subGroupType == 20 )
                  {
                     AV10error = "A " + AV9deviceName + " wallet can not be in the bounty of a Time Encrypted Vault: the " + AV9deviceName + " can not sign it. Open a software or Ruby wallet to accept it";
                  }
               }
            }
            else
            {
               AV10error = "A " + AV9deviceName + " wallet can not be in a group of type '" + StringUtil.Trim( GeneXus.Programs.wallet.gxdomaingrouptype.getDescription(context,AV12groupType)) + "': the " + AV9deviceName + " can not make its signatures. Use a Ruby or a software wallet (a " + AV9deviceName + " wallet can be in a Multi Signature Wallet)";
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
         AV10error = "";
         AV14walletInfo = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         GXt_SdtWalletInfo1 = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         AV9deviceName = "";
         AV11extKeyInfoBIP48 = new GeneXus.Programs.nbitcoin.SdtExtKeyInfo(context);
         GXt_SdtExtKeyInfo2 = new GeneXus.Programs.nbitcoin.SdtExtKeyInfo(context);
         /* GeneXus formulas. */
      }

      private short AV12groupType ;
      private short AV13subGroupType ;
      private bool AV8amIgroupOwner ;
      private string AV10error ;
      private string AV9deviceName ;
      private GeneXus.Programs.wallet.SdtWalletInfo AV14walletInfo ;
      private GeneXus.Programs.wallet.SdtWalletInfo GXt_SdtWalletInfo1 ;
      private GeneXus.Programs.nbitcoin.SdtExtKeyInfo AV11extKeyInfoBIP48 ;
      private GeneXus.Programs.nbitcoin.SdtExtKeyInfo GXt_SdtExtKeyInfo2 ;
      private string aP3_error ;
   }

}
