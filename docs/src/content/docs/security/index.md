---
title: How your data is protected
description: How your wallet, your files and your messages are protected - Argon2id, AES-256-GCM, BIP 39, the Ruby hardware key and its PIN oracle, Trezor and Jade, signed and encrypted messages, and login without a password.
---

We use well-known, widely trusted algorithms, and the security of the Bitcoin network itself. Nothing here is
home-made cryptography that you have to take on faith: the code is
[public](https://github.com/angelonardone/DistributedCryptography).

There are two places where the keys of a wallet can live:

- **In a software wallet**, the keys are in a file on your computer, encrypted with your password.
- **On a hardware key** ([Ruby](#on-ruby-our-hardware-key), [Trezor or Jade](#on-a-trezor-or-a-jade)), the keys
  that spend never leave the device, and you approve every payment on its screen. This is the safest option.

## Your password

Your password is hashed with **Argon2id**, with a 128-bit salt, 8 degrees of parallelism, 10 iterations and
**640 MiB of memory**.

As a reference,
[OWASP](https://github.com/OWASP/CheatSheetSeries/blob/master/cheatsheets/Password_Storage_Cheat_Sheet.md)
recommends a minimum of 19 MiB of memory, 2 iterations and 1 degree of parallelism. The much higher cost makes
guessing passwords slow and expensive for an attacker. It is also why opening a wallet takes a few seconds.

A strong algorithm does not rescue a weak password. Choose a long one.

## Your seed (software wallet)

- The words of your wallet make its **seed** with the **BIP 39** standard, and the seed makes every key (BIP 32).
  In a software wallet created in the application your password takes part as the BIP 39 passphrase, so the words
  alone are not enough to rebuild it. (A wallet restored in the application uses whatever was typed in the
  *passphrase* field. A Ruby, Trezor or Jade wallet has no passphrase: its words alone are the wallet.)
- On disk, the wallet file keeps the **seed**, encrypted with **AES-256-GCM**. The 256-bit key comes from the
  Argon2id hash of your password, and a 128-bit authentication tag guarantees that nothing was changed. The
  secret of the authenticator code and the network of the wallet are encrypted with it.
- The seed is decrypted only for the moment it is needed (opening the wallet, signing a payment) and is then
  discarded. Every payment asks for your password again.

## On Ruby, our hardware key

[Ruby](/wallet/ruby/) is our firmware, based on Blockstream's Jade, on a small M5Stack board with a screen and three
buttons.

- **The words are made on Ruby** and shown only on its screen. To restore, you type them on Ruby too. They never
  go through the computer.
- **Ruby keeps the seed in its memory, encrypted** with AES-256 and an HMAC-SHA256 tag. The key of that encryption
  is made from **your PIN and a secret of the PIN oracle**, so neither alone opens it.
- **The PIN oracle lives in your wallet file**, not on a server. It is Blockstream's *blind oracle*: Ruby never
  sends it the PIN, only a value derived from it, in a signed and encrypted request, and the oracle answers with
  its secret only for the right PIN. The oracle never sees the PIN or the words. In the wallet file, the oracle is
  encrypted with a random key that is itself inside the part encrypted with your password (Argon2id, above).
- **So each piece alone is useless:** Ruby without the wallet file and its password cannot be opened, and the
  wallet file with its password holds no words and no key that can spend.
- **Three wrong PINs** (6 digits) and Ruby erases its encrypted seed, and the oracle erases its record. Your words
  bring the wallet back. A [Duress PIN](/wallet/ruby-menus/) erases the wallet on purpose.
- **What leaves Ruby:** the public keys of the account (never the master public key), the fingerprint of the
  wallet, and the signatures of the payments you approved. At each opening Ruby also gives the application the
  **utility keys** for logging in, chat, groups and files, encrypted for the transfer. They are separate hardened
  keys: they cannot spend, and they reveal nothing about the keys that do. The words of a
  [hot wallet](/wallet/ruby-hot-wallets/) and the shares of a backup leave Ruby only after you confirm them on its
  screen, and always encrypted.
- **What Ruby shows before it signs:** every address paid and its amount, and the fee. The change is hidden only
  when Ruby itself checks that it goes back to its own wallet, or to a group registered on it. Ruby warns when
  something is unusual, for example a fee higher than the amount sent.
- **Only by USB**, no Bluetooth. Unplugging Ruby locks it, and so does a while without use.
- **One network per Ruby** (ruby-1.0.6): the first wallet unlocked ties Ruby to MainNet or to TestNet; a wallet of
  the other kind is refused before the PIN ([One Ruby, one network](/wallet/ruby/#one-ruby-one-network)).

What Ruby does **not** protect against, today:

- **No secure boot and no flash encryption yet**, and the board has no secure element. Malware on a computer Ruby
  is plugged into could write other firmware to it. Up to ruby-1.0.4 the firmware is also a development build;
  ruby-1.0.6 (next release) is the first release build, without the test commands. Until our signed firmware is
  out, use Ruby to learn and to test, on TestNet or with small amounts.
- Whoever has Ruby, the wallet file **and** its password can try PINs again and again (an old copy of the file
  resets the oracle's count). Keep the password strong.
- An unlocked Ruby signs whatever is approved on its buttons. Lock it, or unplug it, when you leave it.

## On a Trezor or a Jade

With a [Trezor](/hardware-keys/trezor/) or a [Jade](/hardware-keys/jade/), the words and the keys that spend stay on
the device, with its official firmware, and you approve every payment on its screen. No password is asked for a
payment.

- **Trezor:** the PIN is checked by the Trezor itself. At each opening the Trezor computes a secret for the
  application (SLIP-0011) from its words, and the utility keys come from it.
- **Jade:** the PIN is checked with a blind oracle that you choose (Blockstream's, or the one in your wallet
  file). The utility keys come from words the Jade gives once (BIP 85), which the wallet file keeps encrypted with
  your password.

See [Hardware keys](/hardware-keys/) to compare the three.

## Advance Brain Wallet

The key of an [Advance Brain Wallet](/wallet/advance-brain-wallet/) is calculated from the phrase, the date and
the number, and from nothing else:

- The phrase goes through **Argon2id** with 640 MiB of memory, 10 iterations and 8 degrees of parallelism. The
  date and the number are the salt of that calculation.
- The result, together with the date and the number, is hashed with SHA-512 into a 512-bit seed. That seed makes
  a standard BIP 32 master key, and the wallet is a normal BIP 84 (native SegWit) wallet (BIP 86, Taproot, for a
  wallet created before the next release).

Nothing random takes part: the same three things always give the same wallet. That is what lets you build it
again from memory, and it is also why the wallet is exactly as strong as what you chose.

## Separate keys for separate jobs

Your wallet derives a different key for each purpose: your bitcoin, logging in (the same key opens the files people
encrypt for you), chat, groups, the data of your wallet, the HSM. They all come from the same seed, so one backup
covers them all, but a key used in one place tells nothing about the others.

## Your data on disk

Each piece of data (notes, passwords, contacts, groups, chat history) is encrypted with its **own random
256-bit key**, using **AES-GCM** with a 128-bit authentication tag. That key is in turn locked with a key of
your wallet. Each item is protected and tamper-evident on its own.

A few things are not encrypted, so that the list of wallets can be shown before you open one: the name of each
wallet, its network and type, and whether it uses an authenticator code (for a Ruby wallet, also the port of the
device and the fingerprint of the wallet).

## The authenticator code

If you turn it on, opening the wallet also asks for a code of an authenticator app (TOTP). Its secret is inside the
part encrypted with your password, and the code is checked after the password opens it. It stops someone who knows
your password from opening the wallet in the application. It does not protect a copy of the wallet file together
with its password: protect the file too.

## Files

A **new random 256-bit key** is created for every file and locked with the public key of the person who may
open it (you, for your own files). The content is encrypted in pieces of 64 KiB with **AES-256-GCM**. The
original file name is encrypted with the content.

When a file is opened, everything is checked. A file is rejected, and nothing is written, if:

- any byte of it was changed,
- pieces were reordered, repeated or removed,
- it was cut short or extended,
- it was encrypted for another wallet.

Memory use does not depend on the size of the file, so there is no size limit in the format.

## Logging in, without a password

The online services do not know a password of yours. To log in, the server sends a random challenge (32 bytes,
valid for 5 minutes and only once), and your wallet signs a text with it and the name of the server, with a key of
the wallet ([BIP 322](https://github.com/bitcoin/bips/blob/master/bip-0322.mediawiki)). Nothing secret is sent, and
a login cannot be replayed, nor used on another server. The server keeps only a hash of the session it gives you.
Your user name comes from your public key.

## Messages between users

Chat messages, invitations and everything the members of a group send each other are **encrypted on the
sender's computer with the public key of the person who must read them**. The servers and relays in between
carry data they cannot read.

Every message is also **signed** by its sender (BIP 322), inside the encryption: the signature covers who sends it,
to whom, when, its type and its content. A message that was changed, forged in somebody else's name, or sent again
is refused. See [What our servers can see](/security/privacy/).

## What stays in memory

While a wallet is open, the application keeps in its memory the utility keys of that wallet (for logging in, chat,
groups and files), never the keys that spend. If the [HSM](/offline/hsm/) is on, its key stays in memory until the
HSM is turned off or the application stops, even after the wallet is closed. With [HSM on Ruby](/offline/hsm-ruby/)
the HSM keys stay on Ruby.

## Sharing a secret

[Consensus Backup](/groups/consensus-backup/), the [Time-Encrypted Vault](/groups/vault/) and
[Split a secret](/offline/split-a-secret/) use **Shamir's secret sharing**: a secret is divided into shares, a
minimum number of shares rebuilds it, and any smaller number reveals nothing at all.

Consensus Backup and the Time-Encrypted Vault split the wallet **seed** with
[codex32 (BIP93)](https://github.com/bitcoin/bips/blob/master/bip-0093.mediawiki), the Bitcoin standard for
Shamir sharing of a seed: every share has a strong checksum, so a damaged or wrong share is detected. A Ruby
wallet splits its seed on Ruby itself. *Split a secret* keeps the general Shamir sharing, for any text. All the
standards the wallet uses are listed in [Bitcoin standards](/security/standards/).

## What you have to do

The algorithms do their part. These are yours:

- **Keep your words safe.** For a software wallet, keep the words and the password, in different places: without
  both, nobody can restore the wallet from the words, not you and not us. For a Ruby, Trezor or Jade wallet the
  words alone are the wallet: guard them as you would the money.
- **Back up your wallet folder.** It holds your encrypted notes, files and passwords.
- **Protect the computer.** Software running on your computer with your permissions can see what you see. Keep
  the system up to date and do not install the wallet on a machine you do not trust. A hardware key protects the
  keys that spend even then; your notes, files and messages are still on the computer.
- **Do not expose the application to the internet** unless you know how to protect it. See
  [IIS (web app)](/install/iis/) and [HSM](/offline/hsm/).
