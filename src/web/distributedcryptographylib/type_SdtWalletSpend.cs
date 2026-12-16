using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Reflection;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
namespace GeneXus.Programs.distributedcryptographylib {
   [Serializable]
   public class SdtWalletSpend : GxUserType, IGxExternalObject
   {
      public SdtWalletSpend( )
      {
         /* Constructor for serialization */
      }

      public SdtWalletSpend( IGxContext context )
      {
         this.context = context;
         initialize();
      }

      private static Hashtable mapper;
      public override string JsonMap( string value )
      {
         if ( mapper == null )
         {
            mapper = new Hashtable();
         }
         return (string)mapper[value]; ;
      }

      public string planpayment( string gxTp_requestJson )
      {
         string returnplanpayment;
         if ( DistributedCryptographyLib_WalletSpend_externalReference == null )
         {
            DistributedCryptographyLib_WalletSpend_externalReference = new DistricutedCryptographyLib.WalletSpend();
         }
         returnplanpayment = "";
         returnplanpayment = (string)(DistributedCryptographyLib_WalletSpend_externalReference.PlanPayment(gxTp_requestJson));
         return returnplanpayment ;
      }

      public string planreplacement( string gxTp_requestJson )
      {
         string returnplanreplacement;
         if ( DistributedCryptographyLib_WalletSpend_externalReference == null )
         {
            DistributedCryptographyLib_WalletSpend_externalReference = new DistricutedCryptographyLib.WalletSpend();
         }
         returnplanreplacement = "";
         returnplanreplacement = (string)(DistributedCryptographyLib_WalletSpend_externalReference.PlanReplacement(gxTp_requestJson));
         return returnplanreplacement ;
      }

      public string signwithkeys( string gxTp_planJson ,
                                  string gxTp_keysJson )
      {
         string returnsignwithkeys;
         if ( DistributedCryptographyLib_WalletSpend_externalReference == null )
         {
            DistributedCryptographyLib_WalletSpend_externalReference = new DistricutedCryptographyLib.WalletSpend();
         }
         returnsignwithkeys = "";
         returnsignwithkeys = (string)(DistributedCryptographyLib_WalletSpend_externalReference.SignWithKeys(gxTp_planJson, gxTp_keysJson));
         return returnsignwithkeys ;
      }

      public string signwithruby( string gxTp_device ,
                                  string gxTp_planJson ,
                                  string gxTp_walletType )
      {
         string returnsignwithruby;
         if ( DistributedCryptographyLib_WalletSpend_externalReference == null )
         {
            DistributedCryptographyLib_WalletSpend_externalReference = new DistricutedCryptographyLib.WalletSpend();
         }
         returnsignwithruby = "";
         returnsignwithruby = (string)(DistributedCryptographyLib_WalletSpend_externalReference.SignWithRuby(gxTp_device, gxTp_planJson, gxTp_walletType));
         return returnsignwithruby ;
      }

      public string signwithjade( string gxTp_device ,
                                  string gxTp_planJson ,
                                  string gxTp_walletType )
      {
         string returnsignwithjade;
         if ( DistributedCryptographyLib_WalletSpend_externalReference == null )
         {
            DistributedCryptographyLib_WalletSpend_externalReference = new DistricutedCryptographyLib.WalletSpend();
         }
         returnsignwithjade = "";
         returnsignwithjade = (string)(DistributedCryptographyLib_WalletSpend_externalReference.SignWithJade(gxTp_device, gxTp_planJson, gxTp_walletType));
         return returnsignwithjade ;
      }

      public string signwithtrezor( string gxTp_device ,
                                    string gxTp_planJson ,
                                    string gxTp_walletType )
      {
         string returnsignwithtrezor;
         if ( DistributedCryptographyLib_WalletSpend_externalReference == null )
         {
            DistributedCryptographyLib_WalletSpend_externalReference = new DistricutedCryptographyLib.WalletSpend();
         }
         returnsignwithtrezor = "";
         returnsignwithtrezor = (string)(DistributedCryptographyLib_WalletSpend_externalReference.SignWithTrezor(gxTp_device, gxTp_planJson, gxTp_walletType));
         return returnsignwithtrezor ;
      }

      public string describe( string gxTp_txHex ,
                              string gxTp_inputsJson ,
                              string gxTp_networkType )
      {
         string returndescribe;
         if ( DistributedCryptographyLib_WalletSpend_externalReference == null )
         {
            DistributedCryptographyLib_WalletSpend_externalReference = new DistricutedCryptographyLib.WalletSpend();
         }
         returndescribe = "";
         returndescribe = (string)(DistributedCryptographyLib_WalletSpend_externalReference.Describe(gxTp_txHex, gxTp_inputsJson, gxTp_networkType));
         return returndescribe ;
      }

      public Object ExternalInstance
      {
         get {
            if ( DistributedCryptographyLib_WalletSpend_externalReference == null )
            {
               DistributedCryptographyLib_WalletSpend_externalReference = new DistricutedCryptographyLib.WalletSpend();
            }
            return DistributedCryptographyLib_WalletSpend_externalReference ;
         }

         set {
            DistributedCryptographyLib_WalletSpend_externalReference = (DistricutedCryptographyLib.WalletSpend)(value);
         }

      }

      [XmlIgnore]
      private static GXTypeInfo _typeProps;
      protected override GXTypeInfo TypeInfo
      {
         get {
            return _typeProps ;
         }

         set {
            _typeProps = value ;
         }

      }

      public void initialize( )
      {
         return  ;
      }

      protected DistricutedCryptographyLib.WalletSpend DistributedCryptographyLib_WalletSpend_externalReference=null ;
   }

}
