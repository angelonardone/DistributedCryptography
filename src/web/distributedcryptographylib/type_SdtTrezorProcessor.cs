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
   public class SdtTrezorProcessor : GxUserType, IGxExternalObject
   {
      public SdtTrezorProcessor( )
      {
         /* Constructor for serialization */
      }

      public SdtTrezorProcessor( IGxContext context )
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

      public string finddevices( )
      {
         string returnfinddevices;
         if ( DistributedCryptographyLib_TrezorProcessor_externalReference == null )
         {
            DistributedCryptographyLib_TrezorProcessor_externalReference = new DistricutedCryptographyLib.TrezorProcessor();
         }
         returnfinddevices = "";
         returnfinddevices = (string)(DistributedCryptographyLib_TrezorProcessor_externalReference.FindDevices());
         return returnfinddevices ;
      }

      public string findemulators( string gxTp_address )
      {
         string returnfindemulators;
         if ( DistributedCryptographyLib_TrezorProcessor_externalReference == null )
         {
            DistributedCryptographyLib_TrezorProcessor_externalReference = new DistricutedCryptographyLib.TrezorProcessor();
         }
         returnfindemulators = "";
         returnfindemulators = (string)(DistributedCryptographyLib_TrezorProcessor_externalReference.FindEmulators(gxTp_address));
         return returnfindemulators ;
      }

      public string status( string gxTp_device )
      {
         string returnstatus;
         if ( DistributedCryptographyLib_TrezorProcessor_externalReference == null )
         {
            DistributedCryptographyLib_TrezorProcessor_externalReference = new DistricutedCryptographyLib.TrezorProcessor();
         }
         returnstatus = "";
         returnstatus = (string)(DistributedCryptographyLib_TrezorProcessor_externalReference.Status(gxTp_device));
         return returnstatus ;
      }

      public string getpublicinfo( string gxTp_device ,
                                   string gxTp_networkType ,
                                   string gxTp_walletType )
      {
         string returngetpublicinfo;
         if ( DistributedCryptographyLib_TrezorProcessor_externalReference == null )
         {
            DistributedCryptographyLib_TrezorProcessor_externalReference = new DistricutedCryptographyLib.TrezorProcessor();
         }
         returngetpublicinfo = "";
         returngetpublicinfo = (string)(DistributedCryptographyLib_TrezorProcessor_externalReference.GetPublicInfo(gxTp_device, gxTp_networkType, gxTp_walletType));
         return returngetpublicinfo ;
      }

      public string getutilitykeys( string gxTp_device ,
                                    string gxTp_networkType ,
                                    string gxTp_walletType )
      {
         string returngetutilitykeys;
         if ( DistributedCryptographyLib_TrezorProcessor_externalReference == null )
         {
            DistributedCryptographyLib_TrezorProcessor_externalReference = new DistricutedCryptographyLib.TrezorProcessor();
         }
         returngetutilitykeys = "";
         returngetutilitykeys = (string)(DistributedCryptographyLib_TrezorProcessor_externalReference.GetUtilityKeys(gxTp_device, gxTp_networkType, gxTp_walletType));
         return returngetutilitykeys ;
      }

      public string showaddress( string gxTp_device ,
                                 string gxTp_networkType ,
                                 string gxTp_walletType ,
                                 int gxTp_chain ,
                                 int gxTp_index )
      {
         string returnshowaddress;
         if ( DistributedCryptographyLib_TrezorProcessor_externalReference == null )
         {
            DistributedCryptographyLib_TrezorProcessor_externalReference = new DistricutedCryptographyLib.TrezorProcessor();
         }
         returnshowaddress = "";
         returnshowaddress = (string)(DistributedCryptographyLib_TrezorProcessor_externalReference.ShowAddress(gxTp_device, gxTp_networkType, gxTp_walletType, gxTp_chain, gxTp_index));
         return returnshowaddress ;
      }

      public string signtransaction( string gxTp_device ,
                                     string gxTp_networkType ,
                                     string gxTp_walletType ,
                                     string gxTp_inputsJson ,
                                     string gxTp_sendTo ,
                                     string gxTp_amountBtc ,
                                     string gxTp_changeTo ,
                                     int gxTp_changeChain ,
                                     int gxTp_changeIndex ,
                                     string gxTp_feeBtc ,
                                     bool gxTp_sendAll )
      {
         string returnsigntransaction;
         if ( DistributedCryptographyLib_TrezorProcessor_externalReference == null )
         {
            DistributedCryptographyLib_TrezorProcessor_externalReference = new DistricutedCryptographyLib.TrezorProcessor();
         }
         returnsigntransaction = "";
         returnsigntransaction = (string)(DistributedCryptographyLib_TrezorProcessor_externalReference.SignTransaction(gxTp_device, gxTp_networkType, gxTp_walletType, gxTp_inputsJson, gxTp_sendTo, gxTp_amountBtc, gxTp_changeTo, gxTp_changeChain, gxTp_changeIndex, gxTp_feeBtc, gxTp_sendAll));
         return returnsigntransaction ;
      }

      public Object ExternalInstance
      {
         get {
            if ( DistributedCryptographyLib_TrezorProcessor_externalReference == null )
            {
               DistributedCryptographyLib_TrezorProcessor_externalReference = new DistricutedCryptographyLib.TrezorProcessor();
            }
            return DistributedCryptographyLib_TrezorProcessor_externalReference ;
         }

         set {
            DistributedCryptographyLib_TrezorProcessor_externalReference = (DistricutedCryptographyLib.TrezorProcessor)(value);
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

      protected DistricutedCryptographyLib.TrezorProcessor DistributedCryptographyLib_TrezorProcessor_externalReference=null ;
   }

}
